using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcSpecialMarkTriggerBlueprintFootprintEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpecialNpcMarkType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpecialNpcMarkType.TrafficLight;
			}
			return (ESpecialNpcMarkType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ConfigDa
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(ByteBuffer _bb)
	{
		return GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(_bb, default);
	}

	public static INpcSpecialMarkTriggerBlueprintFootprintEvent GetRootAsINpcSpecialMarkTriggerBlueprintFootprintEvent(ByteBuffer _bb, INpcSpecialMarkTriggerBlueprintFootprintEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcSpecialMarkTriggerBlueprintFootprintEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
