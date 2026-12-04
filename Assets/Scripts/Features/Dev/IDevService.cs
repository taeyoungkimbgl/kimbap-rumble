using System;

namespace Scripts.Features.Dev
{
    public interface IDevService
    {
        event Action FinishRumbleRequested;

        void SetFinishRumbleAvailable(bool available);
        void SetModalBlocked(bool blocked);
        void SetScreenChanging(bool changing);
    }
}
