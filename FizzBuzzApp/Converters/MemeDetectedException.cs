using System;

namespace FbAPP.Converters
{
    public class MemeDetectedException : Exception
    {
        public MemeDetectedException()
        {
        }

        public MemeDetectedException(string? message) : base(message)
        {
            
        }
    }
}
