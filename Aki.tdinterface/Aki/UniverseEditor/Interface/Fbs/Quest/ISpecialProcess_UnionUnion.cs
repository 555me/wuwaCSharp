using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISpecialProcess_UnionUnion
{
	public ISpecialProcess_Union Type { get; set; }

	public object Value { get; set; }

	public ISpecialProcess_UnionUnion()
	{
		Type = ISpecialProcess_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISpecialProcessT AsISpecialProcess()
	{
		return As<ISpecialProcessT>();
	}

	public static ISpecialProcess_UnionUnion FromISpecialProcess(ISpecialProcessT _ispecialprocess)
	{
		return new ISpecialProcess_UnionUnion
		{
			Type = ISpecialProcess_Union.ISpecialProcess,
			Value = _ispecialprocess
		};
	}

	public ILowMemorySceneSwitchT AsILowMemorySceneSwitch()
	{
		return As<ILowMemorySceneSwitchT>();
	}

	public static ISpecialProcess_UnionUnion FromILowMemorySceneSwitch(ILowMemorySceneSwitchT _ilowmemorysceneswitch)
	{
		return new ISpecialProcess_UnionUnion
		{
			Type = ISpecialProcess_Union.ILowMemorySceneSwitch,
			Value = _ilowmemorysceneswitch
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISpecialProcess_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISpecialProcess_Union.ISpecialProcess => ISpecialProcess.Pack(builder, _o.AsISpecialProcess()).Value, 
			ISpecialProcess_Union.ILowMemorySceneSwitch => ILowMemorySceneSwitch.Pack(builder, _o.AsILowMemorySceneSwitch()).Value, 
			_ => 0, 
		};
	}
}
