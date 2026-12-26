using AppKit;
using MetalBench;

NSApplication.Init();
if (args is ["arrays"])
{
    var scene = Scene.Create();
    var target = scene.Queue.CommandBuffer().RenderCommandEncoder(scene.Pass);
    var encoder = ObjCRuntime.Runtime.GetINativeObject<Metal.IMTLRenderCommandEncoder>(target.Handle, false)!;
    var buffer = ObjCRuntime.Runtime.GetINativeObject<Metal.IMTLBuffer>(scene.Buffer0.Handle, false)!;
    var offsets = System.Runtime.InteropServices.Marshal.AllocHGlobal(16);
    System.Runtime.InteropServices.Marshal.Copy(new long[2], 0, offsets, 2);
    encoder.SetVertexBuffer(buffer, 0, 0);
    Console.WriteLine("One buffer: right");
    encoder.SetVertexBuffers([buffer, buffer], offsets, new NSRange(0, 2));
    Console.WriteLine("Array of buffers: right");
    return;
}

string label = args.Length > 0 ? args[0] : "mac app";
int passes = args.Length > 1 ? int.Parse(args[1]) : 5;
Runner.Run(label, passes, Console.WriteLine);
