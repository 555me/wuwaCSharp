using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSubScreenInitDataUnion
{
	public TSubScreenInitData Type { get; set; }

	public object Value { get; set; }

	public TSubScreenInitDataUnion()
	{
		Type = TSubScreenInitData.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubScreenCustomInitDataT AsISubScreenCustomInitData()
	{
		return As<ISubScreenCustomInitDataT>();
	}

	public static TSubScreenInitDataUnion FromISubScreenCustomInitData(ISubScreenCustomInitDataT _isubscreencustominitdata)
	{
		return new TSubScreenInitDataUnion
		{
			Type = TSubScreenInitData.ISubScreenCustomInitData,
			Value = _isubscreencustominitdata
		};
	}

	public ISubScreenPresetInitDataT AsISubScreenPresetInitData()
	{
		return As<ISubScreenPresetInitDataT>();
	}

	public static TSubScreenInitDataUnion FromISubScreenPresetInitData(ISubScreenPresetInitDataT _isubscreenpresetinitdata)
	{
		return new TSubScreenInitDataUnion
		{
			Type = TSubScreenInitData.ISubScreenPresetInitData,
			Value = _isubscreenpresetinitdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSubScreenInitDataUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSubScreenInitData.ISubScreenCustomInitData => ISubScreenCustomInitData.Pack(builder, _o.AsISubScreenCustomInitData()).Value, 
			TSubScreenInitData.ISubScreenPresetInitData => ISubScreenPresetInitData.Pack(builder, _o.AsISubScreenPresetInitData()).Value, 
			_ => 0, 
		};
	}
}
