using System.Collections.Generic;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public delegate void TSDKQueryGoodsCallback(string msg, bool needReLogin, List<IQueryGoodsResponseData>? data);
