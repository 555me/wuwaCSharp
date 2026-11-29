using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IP4SyncData_UnionUnion
{
	public IP4SyncData_Union Type { get; set; }

	public object Value { get; set; }

	public IP4SyncData_UnionUnion()
	{
		Type = IP4SyncData_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IP4SyncDataT AsIP4SyncData()
	{
		return As<IP4SyncDataT>();
	}

	public static IP4SyncData_UnionUnion FromIP4SyncData(IP4SyncDataT _ip4syncdata)
	{
		return new IP4SyncData_UnionUnion
		{
			Type = IP4SyncData_Union.IP4SyncData,
			Value = _ip4syncdata
		};
	}

	public IEditorSaviorSyncDataT AsIEditorSaviorSyncData()
	{
		return As<IEditorSaviorSyncDataT>();
	}

	public static IP4SyncData_UnionUnion FromIEditorSaviorSyncData(IEditorSaviorSyncDataT _ieditorsaviorsyncdata)
	{
		return new IP4SyncData_UnionUnion
		{
			Type = IP4SyncData_Union.IEditorSaviorSyncData,
			Value = _ieditorsaviorsyncdata
		};
	}

	public IUgsSyncDataT AsIUgsSyncData()
	{
		return As<IUgsSyncDataT>();
	}

	public static IP4SyncData_UnionUnion FromIUgsSyncData(IUgsSyncDataT _iugssyncdata)
	{
		return new IP4SyncData_UnionUnion
		{
			Type = IP4SyncData_Union.IUgsSyncData,
			Value = _iugssyncdata
		};
	}

	public static int Pack(FlatBufferBuilder builder, IP4SyncData_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IP4SyncData_Union.IP4SyncData => IP4SyncData.Pack(builder, _o.AsIP4SyncData()).Value, 
			IP4SyncData_Union.IEditorSaviorSyncData => IEditorSaviorSyncData.Pack(builder, _o.AsIEditorSaviorSyncData()).Value, 
			IP4SyncData_Union.IUgsSyncData => IUgsSyncData.Pack(builder, _o.AsIUgsSyncData()).Value, 
			_ => 0, 
		};
	}
}
