using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenInitData_UnionUnion
{
	public ISubScreenInitData_Union Type { get; set; }

	public object Value { get; set; }

	public ISubScreenInitData_UnionUnion()
	{
		Type = ISubScreenInitData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISubScreenInitDataT AsISubScreenInitData()
	{
		return As<ISubScreenInitDataT>();
	}

	public static ISubScreenInitData_UnionUnion FromISubScreenInitData(ISubScreenInitDataT _isubscreeninitdata)
	{
		return new ISubScreenInitData_UnionUnion
		{
			Type = ISubScreenInitData_Union.ISubScreenInitData,
			Value = _isubscreeninitdata
		};
	}

	public ISubScreenPresetInitDataT AsISubScreenPresetInitData()
	{
		return As<ISubScreenPresetInitDataT>();
	}

	public static ISubScreenInitData_UnionUnion FromISubScreenPresetInitData(ISubScreenPresetInitDataT _isubscreenpresetinitdata)
	{
		return new ISubScreenInitData_UnionUnion
		{
			Type = ISubScreenInitData_Union.ISubScreenPresetInitData,
			Value = _isubscreenpresetinitdata
		};
	}

	public ISubScreenCustomInitDataT AsISubScreenCustomInitData()
	{
		return As<ISubScreenCustomInitDataT>();
	}

	public static ISubScreenInitData_UnionUnion FromISubScreenCustomInitData(ISubScreenCustomInitDataT _isubscreencustominitdata)
	{
		return new ISubScreenInitData_UnionUnion
		{
			Type = ISubScreenInitData_Union.ISubScreenCustomInitData,
			Value = _isubscreencustominitdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISubScreenInitData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISubScreenInitData_Union.ISubScreenInitData => ISubScreenInitData.Pack(builder, _o.AsISubScreenInitData()).Value, 
			ISubScreenInitData_Union.ISubScreenPresetInitData => ISubScreenPresetInitData.Pack(builder, _o.AsISubScreenPresetInitData()).Value, 
			ISubScreenInitData_Union.ISubScreenCustomInitData => ISubScreenCustomInitData.Pack(builder, _o.AsISubScreenCustomInitData()).Value, 
			_ => 0, 
		};
	}
}
