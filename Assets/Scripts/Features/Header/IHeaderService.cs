using System;

namespace Scripts.Features.Header
{
    public interface IHeaderService
    {
        void Apply(string title, bool backVisible);
        void SetInputEnabled(bool enabled);
        event Action BackRequested;
    }
}
