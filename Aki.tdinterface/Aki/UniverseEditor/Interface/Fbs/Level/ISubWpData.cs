using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public struct ISubWpData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SubWpId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Location
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISubWpData GetRootAsISubWpData(ByteBuffer _bb)
	{
		return GetRootAsISubWpData(_bb, default);
	}

	public static ISubWpData GetRootAsISubWpData(ByteBuffer _bb, ISubWpData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubWpData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISubWpData> CreateISubWpData(FlatBufferBuilder builder, int SubWpId = 0, Offset<IVectorInfo> LocationOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLocation(builder, LocationOffset);
		AddSubWpId(builder, SubWpId);
		return EndISubWpData(builder);
	}

	public static void StartISubWpData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSubWpId(FlatBufferBuilder builder, int subWpId)
	{
		builder.AddInt(0, subWpId, 0);
	}

	public static void AddLocation(FlatBufferBuilder builder, Offset<IVectorInfo> locationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, locationOffset.Value, 0);
	}

	public static Offset<ISubWpData> EndISubWpData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubWpData>(builder.EndTable());
	}

	public ISubWpDataT UnPack()
	{
		ISubWpDataT subWpDataT = new ISubWpDataT();
		UnPackTo(subWpDataT);
		return subWpDataT;
	}

	public void UnPackTo(ISubWpDataT _o)
	{
		_o.SubWpId = SubWpId;
		_o.Location = (Location.HasValue ? Location.Value.UnPack() : null);
	}

	public static Offset<ISubWpData> Pack(FlatBufferBuilder builder, ISubWpDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> locationOffset = ((_o.Location == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Location));
		return CreateISubWpData(builder, _o.SubWpId, locationOffset);
	}
}
