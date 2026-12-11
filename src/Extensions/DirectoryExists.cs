using Bonsai;
using System;
using System.ComponentModel;
using System.IO;
using System.Reactive.Linq;

[Combinator]
[Description("Returns true if the directory exists and is reachable.")]
[WorkflowElementCategory(ElementCategory.Transform)]
public class DirectoryExists
{
    public IObservable<bool> Process(IObservable<string> source)
    {
        return source.Select(path => Directory.Exists(path));
    }
}