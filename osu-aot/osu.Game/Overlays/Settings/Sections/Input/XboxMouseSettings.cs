#if XBOX

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterfaceV2;

namespace osu.Game.Overlays.Settings.Sections.Input
{
    public partial class XboxMouseSettings : InputSubsection
    {
        private readonly UwpMouseHandler mouse;

        protected override LocalisableString Header => "Xbox Mouse";

        protected override bool IsToggleable => false;

        public XboxMouseSettings(UwpMouseHandler mouse)
            : base(mouse)
        {
            this.mouse = mouse;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            AddRange(new Drawable[]
            {
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = "Automatic DPI detection (experimental)",
                    HintText = "Hardware DPI detection is not implemented yet.",
                    Current = mouse.AutoDetectDpi,
                }),

                new SettingsItemV2(new FormSliderBar<int>
                {
                    Caption = "Mouse DPI (reserved)",
                    Current = mouse.MouseDpi,
                    KeyboardStep = 1,
                    TransferValueOnCommit = true,
                    LabelFormat = v => $"{v} DPI",
                }),

                new SettingsItemV2(new FormSliderBar<float>
                {
                    Caption = "Mouse sensitivity",
                    Current = mouse.MouseSpeed,
                    KeyboardStep = 0.001f,
                    TransferValueOnCommit = true,
                    LabelFormat = v => $"{v:0.000}x",
                }),
            });
        }
    }
}

#endif
