using Microsoft.AspNetCore.Hosting;

namespace Authentication.Infrastructure;

public class EmailBlockList
{
    private readonly HashSet<string> fakeDomains;

    public EmailBlockList(IWebHostEnvironment env)
    {
        fakeDomains = new HashSet<string>();

        var filePath = Path.Combine(env.ContentRootPath, "disposable_email_blocklist.conf");
        if (!File.Exists(filePath))
            throw new FileNotFoundException("disposable_email_blocklist.conf not found", filePath);

        foreach (var domain in File.ReadAllLines(filePath))
            if (!string.IsNullOrWhiteSpace(domain))
                fakeDomains.Add(domain.Trim());
    }

    public bool IsBlocked(string email)
    {
        var domain = email.Split('@')[1];
        return fakeDomains.Contains(domain);
    }
}