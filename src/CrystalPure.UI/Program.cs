using CrystalPure.UI.Forms;
using CrystalPure.UI.Infrastructure;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraEditors;

namespace CrystalPure.UI;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        WindowsFormsSettings.SetDPIAware();
        BonusSkins.Register();
        SkinManager.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle("WXI");

        AppSession? session = null;

        Application.ThreadException += (_, e) => UiHelper.HataGoster(e.Exception, session, "ThreadException");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                UiHelper.HataGoster(ex, session, "UnhandledException");
        };

        try
        {
            session = new AppSession();
            using (session)
            {
                if (args.Length >= 3 && args[0].Equals("--export-showcase", StringComparison.OrdinalIgnoreCase))
                {
                    ShowcaseExporter.TumCiktilariUret(session, args[1], args[2]);
                    return;
                }

                Application.Run(new MainRibbonForm(session));
            }
        }
        catch (Exception ex)
        {
            UiHelper.HataGoster(ex, session, "Startup");
        }
    }
}
