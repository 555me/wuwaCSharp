using System;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Input;

public class PanoramicInputLayer : InputLayer
{
	public void Init()
	{
	}

	public override EInputLayer GetLayerType()
	{
		return EInputLayer.Panoramic;
	}

	public override SInputCommand? HandleRelease(EInputAction action, float time)
	{
		if ((byte)action == 13)
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)46, "[环视] HandleRelease1 锁定目标 HandleRelease", default(ReadOnlySpan<(string, object)>));
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandlePress(EInputAction action, float time)
	{
		if ((byte)action == 13)
		{
			PanoramicController.Instance.InteractPawn();
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override SInputCommand? HandleHold(EInputAction action, float time)
	{
		if ((byte)action == 13)
		{
			return InputLayer.GetSwallowCommand();
		}
		return null;
	}

	public override bool DispatchPressEvent(EInputAction action, float time)
	{
		if ((byte)action == 13)
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)68, "[环视] 忽略DispatchPressEvent事件", new ReadOnlySpan<(string, object)>(("action", (object)action)));
			return true;
		}
		return false;
	}

	public override bool DispatchReleaseEvent(EInputAction action, float time)
	{
		if ((byte)action == 13)
		{
			Log.Instance.Info((ELogModule)310, (ELogAuthor)68, "[环视] 忽略DispatchReleaseEvent事件", new ReadOnlySpan<(string, object)>(("action", (object)action)));
			return true;
		}
		return false;
	}
}
