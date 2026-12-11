using Bonsai;
using System;
using System.ComponentModel;
using System.IO;
using System.Reactive.Linq;
using System.Text;

[Combinator]
[Description("Returns true if the last robocopy run in the log has started but not ended.")]
[WorkflowElementCategory(ElementCategory.Transform)]
public class RobocopyLogRunning
{
    public IObservable<bool> Process(IObservable<string> source)
    {
        return source.Select(IsRunning);
    }

    static bool IsRunning(string logPath)
    {
        if (!File.Exists(logPath)) return false;
        const int tailBytes = 65536;
        using (var stream = new FileStream(logPath, FileMode.Open, FileAccess.Read,
                                           FileShare.ReadWrite | FileShare.Delete))
        {
            stream.Seek(Math.Max(0, stream.Length - tailBytes), SeekOrigin.Begin);
            using (var reader = new StreamReader(stream, Encoding.Default))
            {
                var text = reader.ReadToEnd();
                var lastStarted = text.LastIndexOf("Started :", StringComparison.Ordinal);
                var lastEnded = text.LastIndexOf("Ended :", StringComparison.Ordinal);
                return lastStarted > lastEnded;
            }
        }
    }
}