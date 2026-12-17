
using Operations.SurfaceSegmentChaining.Basics;

namespace Operations.SurfaceSegmentChaining.Chaining.Diagnostics
{
    internal class ChainingExceptionQ<T>: InvalidOperationException
    {
        public ChainingExceptionQ(string message, List<LoggingElementQ> loggingElements, IReadOnlyList<SurfaceRayContainerQ<T>> referenceArray):base(message) {
            ReferenceArray = referenceArray;
            Logs = loggingElements.Select(l => new LoggedElementQ(l)).ToList();
        }

        public IReadOnlyList<LoggedElementQ> Logs { get; }
        public IReadOnlyList<SurfaceRayContainerQ<T>> ReferenceArray { get; }
    }

    internal class LoggingElementQ
    {
        public string Note { get; set; }
        public int Start { get; set; }
        public List<int> Chaining { get; set; } = new List<int>();
    }

    internal class LoggedElementQ
    {
        public LoggedElementQ(LoggingElementQ element)
        {
            Note = element.Note;
            Start = element.Start;
            Chaining = element.Chaining;
        }
        public string Note { get; }
        public int Start { get; }
        public IReadOnlyList<int> Chaining { get; }
    }

}
