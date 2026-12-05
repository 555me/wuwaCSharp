using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeEntityCamp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetEntity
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

	public ECamp Camp
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECamp.Player;
			}
			return (ECamp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeEntityCamp GetRootAsIChangeEntityCamp(ByteBuffer _bb)
	{
		return GetRootAsIChangeEntityCamp(_bb, default);
	}

	public static IChangeEntityCamp GetRootAsIChangeEntityCamp(ByteBuffer _bb, IChangeEntityCamp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeEntityCamp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeEntityCamp> CreateIChangeEntityCamp(FlatBufferBuilder builder, int TargetEntity = 0, ECamp Camp = ECamp.Player)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetEntity(builder, TargetEntity);
		AddCamp(builder, Camp);
		return EndIChangeEntityCamp(builder);
	}

	public static void StartIChangeEntityCamp(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTargetEntity(FlatBufferBuilder builder, int targetEntity)
	{
		builder.AddInt(0, targetEntity, 0);
	}

	public static void AddCamp(FlatBufferBuilder builder, ECamp camp)
	{
		builder.AddByte(1, (byte)camp, (byte)0);
	}

	public static Offset<IChangeEntityCamp> EndIChangeEntityCamp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeEntityCamp>(builder.EndTable());
	}

	public IChangeEntityCampT UnPack()
	{
		IChangeEntityCampT changeEntityCampT = new IChangeEntityCampT();
		UnPackTo(changeEntityCampT);
		return changeEntityCampT;
	}

	public void UnPackTo(IChangeEntityCampT _o)
	{
		_o.TargetEntity = TargetEntity;
		_o.Camp = Camp;
	}

	public static Offset<IChangeEntityCamp> Pack(FlatBufferBuilder builder, IChangeEntityCampT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeEntityCamp(builder, _o.TargetEntity, _o.Camp);
	}
}
