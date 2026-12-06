// This app will poll email for Plex server actions
// Author: DEW

using System.Reflection;


#if PRODUCTION
    Console.WriteLine("Running in production");
#else
using System.Reflection;

Console.WriteLine("Not production");
#endif

while (true) // continuous poll for new command
{
    string latestMessageId = await GetLatestMessageId();

    string lastProcessedId = null;
    if (latestMessageId != lastProcessedId)
    {
        string subject =
            await GetSubject(latestMessageId);

        Console.WriteLine(
            $"New email received: {subject}");

        // Trigger your custom action here

        lastProcessedId = latestMessageId;
    }

    await Task.Delay(
        TimeSpan.FromMinutes(1));
}

async Task<string> GetSubject(string latestMessageId)
{
    throw new NotImplementedException();
    //-----------

    var value = Assembly.GetExecutingAssembly()
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(a => a.Key == "VpnName")
        ?.Value;

    Console.WriteLine(value);
}

async Task<string> GetLatestMessageId()
{
    throw new NotImplementedException();
}