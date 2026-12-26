using System.Text;
using CoreAnimation;
using Foundation;
using MetalExamples;
using ObjCRuntime;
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
/// A view whose layer is a CAMetalLayer. The window comes from .NET for iOS and the binding draws in it.
/// </summary>
[Register("MetalView")]
public class MetalView : UIView
{
    [Export("layerClass")]
    public static Class LayerClass() => new(typeof(CAMetalLayer));
}

/// <summary>
/// Runs the examples, draws in the window and leaves results.txt in Documents after 60 frames. Its first line is DONE
/// or ERROR.
/// </summary>
[Register("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate
{
    private const int Frames = 60;

    private readonly StringBuilder results = new();
    private string status = "DONE";
    private LayerTriangle? triangle;
    private int frame;

    [Export("window")]
    public UIWindow? Window { get; set; }

    [Export("scene:willConnectToSession:options:")]
    public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        MetalView view = new();
        this.Window = new UIWindow((UIWindowScene)scene) { RootViewController = new UIViewController { View = view } };
        this.Window.MakeKeyAndVisible();
        this.Run(() =>
        {
            if (!Examples.Run(line => this.results.AppendLine(line), null))
            {
                this.status = "ERROR";
            }

            double width = this.Window.Bounds.Width * this.Window.Screen.Scale;
            double height = this.Window.Bounds.Height * this.Window.Screen.Scale;
            this.triangle = new LayerTriangle(view.Layer.Handle, width, height);
        });

        CADisplayLink.Create(this.Draw).AddToRunLoop(NSRunLoop.Main, NSRunLoopMode.Default);
    }

    private void Draw()
    {
        if (this.status == "DONE")
        {
            this.Run(this.triangle!.Draw);
        }

        if (++this.frame == Frames)
        {
            string documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string temporary = Path.Combine(documents, "results.tmp");
            File.WriteAllText(temporary, $"{this.status}\n{this.results}Window: {Frames} frames\n");
            File.Move(temporary, Path.Combine(documents, "results.txt"), true);
        }
    }

    private void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            this.status = "ERROR";
            this.results.AppendLine(exception.ToString());
        }
    }
}
