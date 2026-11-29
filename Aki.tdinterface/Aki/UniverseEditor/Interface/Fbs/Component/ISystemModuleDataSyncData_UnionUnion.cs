using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISystemModuleDataSyncData_UnionUnion
{
	public ISystemModuleDataSyncData_Union Type { get; set; }

	public object Value { get; set; }

	public ISystemModuleDataSyncData_UnionUnion()
	{
		Type = ISystemModuleDataSyncData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISystemModuleDataSyncDataT AsISystemModuleDataSyncData()
	{
		return As<ISystemModuleDataSyncDataT>();
	}

	public static ISystemModuleDataSyncData_UnionUnion FromISystemModuleDataSyncData(ISystemModuleDataSyncDataT _isystemmoduledatasyncdata)
	{
		return new ISystemModuleDataSyncData_UnionUnion
		{
			Type = ISystemModuleDataSyncData_Union.ISystemModuleDataSyncData,
			Value = _isystemmoduledatasyncdata
		};
	}

	public ISystemModuleDataSyncMotorRacingT AsISystemModuleDataSyncMotorRacing()
	{
		return As<ISystemModuleDataSyncMotorRacingT>();
	}

	public static ISystemModuleDataSyncData_UnionUnion FromISystemModuleDataSyncMotorRacing(ISystemModuleDataSyncMotorRacingT _isystemmoduledatasyncmotorracing)
	{
		return new ISystemModuleDataSyncData_UnionUnion
		{
			Type = ISystemModuleDataSyncData_Union.ISystemModuleDataSyncMotorRacing,
			Value = _isystemmoduledatasyncmotorracing
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISystemModuleDataSyncData_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISystemModuleDataSyncData_Union.ISystemModuleDataSyncData => ISystemModuleDataSyncData.Pack(builder, _o.AsISystemModuleDataSyncData()).Value, 
			ISystemModuleDataSyncData_Union.ISystemModuleDataSyncMotorRacing => ISystemModuleDataSyncMotorRacing.Pack(builder, _o.AsISystemModuleDataSyncMotorRacing()).Value, 
			_ => 0, 
		};
	}
}
