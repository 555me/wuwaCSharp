using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInhalationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IInhalationMatching? InhalationMatching
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IInhalationMatching).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInhalationPerformance InhalationPerformanceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TInhalationPerformance.NONE;
			}
			return (TInhalationPerformance)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IInhalationConfig GetRootAsIInhalationConfig(ByteBuffer _bb)
	{
		return GetRootAsIInhalationConfig(_bb, default);
	}

	public static IInhalationConfig GetRootAsIInhalationConfig(ByteBuffer _bb, IInhalationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInhalationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InhalationPerformance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRoleInhalation InhalationPerformanceAsIRoleInhalation()
	{
		return this.InhalationPerformance<IRoleInhalation>().Value;
	}

	public ISceneItemInhalation InhalationPerformanceAsISceneItemInhalation()
	{
		return this.InhalationPerformance<ISceneItemInhalation>().Value;
	}
}
