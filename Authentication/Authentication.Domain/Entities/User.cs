using System.Security.Cryptography;
using System.Text;

namespace Authentication.Domain.Entities;

public class User : BaseEntity<Guid>
{
    public string UserName { get; private set; } = string.Empty;
    public string? DisplayName { get; private set; }
    public byte[] PasswordHash { get; private set; } = [];
    public byte[] PasswordSalt { get; private set; } = [];
    public Guid? RecoveryToken { get; private set; }
    public DateTimeOffset? RecoveryExpirationTimestamp { get; private set; }
    public string Roles { get; private set; } = string.Empty;
    public bool Suspended { get; private set; }
    public List<Session> Sessions { get; private set; } = [];

    private User() : base() { }

    public static Result<User> Create(
        string userName,
        string password,
        string roles,
        string? displayName = null,
        Guid? userId = null)
    {
        var user = new User
        {
            Id = userId ?? Guid.NewGuid(),
            UserName = userName,
            Roles = roles,
            DisplayName = displayName,
        };
        user.ChangePassword(password);

        return Pass(user);
    }

    public Result Update(string displayName, string? roles)
    {
        DisplayName = displayName;

        if (!string.IsNullOrEmpty(roles))
            Roles = roles;

        RefreshTimestamp();

        return Pass();
    }

    public Result VerifyPassword(string password)
    {
        using (var hmac = new HMACSHA512(PasswordSalt))
        {
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            if (computedHash.SequenceEqual(PasswordHash))
                return Pass();
            else
                return Fail(Failure.WrongCredentials, "نام کاربری و یا رمز عبور اشتباه است");
        }
    }

    public Result<Session> CreateSession()
    {
        var result = Session.Create();
        if (!result.Successful)
            return Fail(result);

        if (Sessions.Count >= 10)
            return Fail(Failure.AccessDenied, "امکان ورود از بیش از 10 دستگاه وجود ندارد");

        Sessions.Add(result.Data);
        RefreshTimestamp();

        return Pass(result.Data);

    }

    public Result SetRecoveryToken()
    {
        RecoveryToken = Guid.NewGuid();
        RecoveryExpirationTimestamp = DateTimeOffset.Now.AddHours(1);
        RefreshTimestamp();

        return Pass();
    }

    public Result ResetPassword(string password)
    {
        if (RecoveryExpirationTimestamp < DateTimeOffset.Now)
            Fail(Failure.WrongCredentials, "توکن ارسال شده منقضی شده است، لطفا مجددا درخواست بازیابی رمز عبور را ارسال نمائید");

        var changePasswordResult = ChangePassword(password);
        if (!changePasswordResult.Successful)
            Fail(changePasswordResult);

        RecoveryToken = null;
        RecoveryExpirationTimestamp = null;
        RefreshTimestamp();

        return Pass();
    }

    public Result ChangePassword(string password)
    {
        // handle password complexity here
        using (var hmac = new HMACSHA512())
        {
            PasswordSalt = hmac.Key;
            PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
        RefreshTimestamp();

        return Pass();
    }

    public Result Suspend()
    {
        Suspended = true;
        RecoveryToken = null;
        RecoveryExpirationTimestamp = null;
        Sessions.Clear();
        RefreshTimestamp();

        return Pass();
    }


    public Result Activate()
    {
        Suspended = false;
        RefreshTimestamp();

        return Pass();
    }

    public Result PurgeSessionsExcept(Guid refreshToken)
    {
        RecoveryToken = null;
        RecoveryExpirationTimestamp = null;
        Sessions.RemoveAll(x => x.RefreshToken != refreshToken);
        RefreshTimestamp();

        return Pass();
    }
}