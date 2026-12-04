using System;

namespace Scripts.Features.Footer
{
    public sealed class FooterContext
    {
        public FooterType Type { get; }
        public string FirstLabel { get; }
        public bool FirstEnabled { get; }
        public Action FirstAction { get; }
        public string SecondLabel { get; }
        public bool SecondEnabled { get; }
        public Action SecondAction { get; }
        public string PageText { get; }
        public bool PageVisible { get; }
        public bool PreviousEnabled { get; }
        public Action PreviousAction { get; }
        public bool NextEnabled { get; }
        public Action NextAction { get; }

        public bool HasStandardActions => Type == FooterType.Home || Type == FooterType.Inventory
            || Type == FooterType.Result;
        public bool HasSecondAction => Type == FooterType.Home || Type == FooterType.Result;
        public bool HasPagination => Type == FooterType.Album || Type == FooterType.PhotoDetail;

        public FooterContext(FooterType type, string firstLabel = "", bool firstEnabled = false,
            Action firstAction = null, string secondLabel = "", bool secondEnabled = false,
            Action secondAction = null, string pageText = "", bool pageVisible = false,
            bool previousEnabled = false, Action previousAction = null,
            bool nextEnabled = false, Action nextAction = null)
        {
            Type = type;
            FirstLabel = firstLabel;
            FirstEnabled = firstEnabled;
            FirstAction = firstAction;
            SecondLabel = secondLabel;
            SecondEnabled = secondEnabled;
            SecondAction = secondAction;
            PageText = pageText;
            PageVisible = pageVisible;
            PreviousEnabled = previousEnabled;
            PreviousAction = previousAction;
            NextEnabled = nextEnabled;
            NextAction = nextAction;
        }
    }
}
