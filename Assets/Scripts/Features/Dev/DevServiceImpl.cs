using System;
using VContainer;

namespace Scripts.Features.Dev
{
    public sealed class DevServiceImpl : IDevService
    {
        [Inject] DevModel _model;

        public event Action FinishRumbleRequested
        {
            add => _model.FinishRumbleRequested += value;
            remove => _model.FinishRumbleRequested -= value;
        }

        public void SetFinishRumbleAvailable(bool available) => _model.SetFinishRumbleAvailable(available);
        public void SetModalBlocked(bool blocked) => _model.SetModalBlocked(blocked);
        public void SetScreenChanging(bool changing) => _model.SetScreenChanging(changing);
    }
}
