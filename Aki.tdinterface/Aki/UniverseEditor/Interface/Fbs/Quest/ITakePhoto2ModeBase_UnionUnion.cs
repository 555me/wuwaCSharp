using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2ModeBase_UnionUnion
{
	public ITakePhoto2ModeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITakePhoto2ModeBase_UnionUnion()
	{
		Type = ITakePhoto2ModeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITakePhoto2ModeBaseT AsITakePhoto2ModeBase()
	{
		return As<ITakePhoto2ModeBaseT>();
	}

	public static ITakePhoto2ModeBase_UnionUnion FromITakePhoto2ModeBase(ITakePhoto2ModeBaseT _itakephoto2modebase)
	{
		return new ITakePhoto2ModeBase_UnionUnion
		{
			Type = ITakePhoto2ModeBase_Union.ITakePhoto2ModeBase,
			Value = _itakephoto2modebase
		};
	}

	public ITakePhoto2BeforeYourEyesModeT AsITakePhoto2BeforeYourEyesMode()
	{
		return As<ITakePhoto2BeforeYourEyesModeT>();
	}

	public static ITakePhoto2ModeBase_UnionUnion FromITakePhoto2BeforeYourEyesMode(ITakePhoto2BeforeYourEyesModeT _itakephoto2beforeyoureyesmode)
	{
		return new ITakePhoto2ModeBase_UnionUnion
		{
			Type = ITakePhoto2ModeBase_Union.ITakePhoto2BeforeYourEyesMode,
			Value = _itakephoto2beforeyoureyesmode
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITakePhoto2ModeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITakePhoto2ModeBase_Union.ITakePhoto2ModeBase => ITakePhoto2ModeBase.Pack(builder, _o.AsITakePhoto2ModeBase()).Value, 
			ITakePhoto2ModeBase_Union.ITakePhoto2BeforeYourEyesMode => ITakePhoto2BeforeYourEyesMode.Pack(builder, _o.AsITakePhoto2BeforeYourEyesMode()).Value, 
			_ => 0, 
		};
	}
}
