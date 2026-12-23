using System.Collections.Concurrent;

namespace PersonalTravelPlan.Api.Tests;

internal sealed class RecordingErrorLoggerProvider : ILoggerProvider {
    private readonly ConcurrentQueue<(Exception? Exception, string Message)> m_errors = new();

    internal IReadOnlyList<(Exception? Exception, string Message)> Errors => m_errors.ToArray();

    public ILogger CreateLogger(string categoryName) {
        return new RecordingErrorLogger(m_errors);
    }

    public void Dispose() {
    }

    private sealed class RecordingErrorLogger : ILogger {
        private readonly ConcurrentQueue<(Exception? Exception, string Message)> m_errors;

        public RecordingErrorLogger(ConcurrentQueue<(Exception? Exception, string Message)> errors) {
            m_errors = errors;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel) {
            return logLevel is LogLevel.Error or LogLevel.Critical;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) {
            if (IsEnabled(logLevel)) {
                m_errors.Enqueue((exception, formatter(state, exception)));
            }
        }
    }
}
