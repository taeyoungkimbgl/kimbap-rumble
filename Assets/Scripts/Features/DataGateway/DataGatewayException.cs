using System;

namespace Scripts.Features.DataGateway
{
    public sealed class DataGatewayException : Exception
    {
        internal string InitializationStage { get; }

        public DataGatewayException(string message, Exception innerException)
            : base(message, innerException) { }

        internal DataGatewayException(string message, Exception innerException, string initializationStage)
            : this(message, innerException)
        {
            InitializationStage = initializationStage;
        }
    }
}
