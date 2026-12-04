using VContainer;

namespace Scripts.Common.Features.Config
{
    public class ConfigPresenter
    {
        [Inject] ConfigModel _model;
        [Inject] IConfigEnviourment _configEnviourment;

        public void Initialize()
        {
            _model.Selection ??= _configEnviourment.GetEnviourment();
        }
    }
}
