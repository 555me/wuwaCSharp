using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFoxAutoJump : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? LandPosition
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

	public static IFoxAutoJump GetRootAsIFoxAutoJump(ByteBuffer _bb)
	{
		return GetRootAsIFoxAutoJump(_bb, default);
	}

	public static IFoxAutoJump GetRootAsIFoxAutoJump(ByteBuffer _bb, IFoxAutoJump obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFoxAutoJump __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFoxAutoJump> CreateIFoxAutoJump(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, Offset<IVectorInfo> LandPositionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLandPosition(builder, LandPositionOffset);
		AddType(builder, Type);
		return EndIFoxAutoJump(builder);
	}

	public static void StartIFoxAutoJump(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLandPosition(FlatBufferBuilder builder, Offset<IVectorInfo> landPositionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, landPositionOffset.Value, 0);
	}

	public static Offset<IFoxAutoJump> EndIFoxAutoJump(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFoxAutoJump>(builder.EndTable());
	}

	public IFoxAutoJumpT UnPack()
	{
		IFoxAutoJumpT foxAutoJumpT = new IFoxAutoJumpT();
		UnPackTo(foxAutoJumpT);
		return foxAutoJumpT;
	}

	public void UnPackTo(IFoxAutoJumpT _o)
	{
		_o.Type = Type;
		_o.LandPosition = (LandPosition.HasValue ? LandPosition.Value.UnPack() : null);
	}

	public static Offset<IFoxAutoJump> Pack(FlatBufferBuilder builder, IFoxAutoJumpT _o)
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
		Offset<IVectorInfo> landPositionOffset = ((_o.LandPosition == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LandPosition));
		return CreateIFoxAutoJump(builder, _o.Type, landPositionOffset);
	}
}
