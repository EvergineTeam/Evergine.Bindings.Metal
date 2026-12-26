using System.Text;
using CoreFoundation;
using Foundation;
using MetalBench;
using UIKit;

UIApplication.Main(args, null, typeof(AppDelegate));

/// <summary>
/// The application delegate. The window belongs to <see cref="SceneDelegate"/>.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : UIResponder, IUIApplicationDelegate
{
    [Export("application:didFinishLaunchingWithOptions:")]
    public bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions) => true;
}

/// <summary>
/// Runs the benchmark and leaves results.txt in Documents. Its first line is DONE or ERROR.
/// </summary>
[Register("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
    [Export("window")]
    public UIWindow? Window { get; set; }

    [Export("scene:willConnectToSession:options:")]
    public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        UITextView view = new() { Editable = false, Text = "Running" };
        this.Window = new UIWindow((UIWindowScene)scene) { RootViewController = new UIViewController { View = view } };
        this.Window.MakeKeyAndVisible();
        UIApplication.SharedApplication.IdleTimerDisabled = true;

        string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        DispatchQueue.GetGlobalQueue(DispatchQualityOfService.UserInteractive).DispatchAsync(() =>
        {
            StringBuilder results = new();
            string status = "DONE";
            try
            {
                Runner.Run($"iOS {Environment.Version}", 5, line => results.AppendLine(line));
            }
            catch (Exception exception)
            {
                status = "ERROR";
                results.AppendLine(exception.ToString());
            }

            string temporary = Path.Combine(documents, "results.tmp");
            File.WriteAllText(temporary, $"{status}\n{results}");
            File.Move(temporary, Path.Combine(documents, "results.txt"), true);
            this.BeginInvokeOnMainThread(() => view.Text = $"{status}\n{results}");
        });
    }
}
