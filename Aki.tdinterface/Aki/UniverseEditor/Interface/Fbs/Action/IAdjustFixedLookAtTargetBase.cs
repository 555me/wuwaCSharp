using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedLookAtTargetBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFixedLookAtTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFixedLookAtTargetType.RangeEntity;
			}
			return (EFixedLookAtTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdjustFixedLookAtTargetBase GetRootAsIAdjustFixedLookAtTargetBase(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedLookAtTargetBase(_bb, default);
	}

	public static IAdjustFixedLookAtTargetBase GetRootAsIAdjustFixedLookAtTargetBase(ByteBuffer _bb, IAdjustFixedLookAtTargetBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedLookAtTargetBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdjustFixedLookAtTargetBase> CreateIAdjustFixedLookAtTargetBase(FlatBufferBuilder builder, EFixedLookAtTargetType Type = EFixedLookAtTargetType.RangeEntity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAdjustFixedLookAtTargetBase(builder);
	}

	public static void StartIAdjustFixedLookAtTargetBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFixedLookAtTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAdjustFixedLookAtTargetBase> EndIAdjustFixedLookAtTargetBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedLookAtTargetBase>(builder.EndTable());
	}

	public IAdjustFixedLookAtTargetBaseT UnPack()
	{
		IAdjustFixedLookAtTargetBaseT adjustFixedLookAtTargetBaseT = new IAdjustFixedLookAtTargetBaseT();
		UnPackTo(adjustFixedLookAtTargetBaseT);
		return adjustFixedLookAtTargetBaseT;
	}

	public void UnPackTo(IAdjustFixedLookAtTargetBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAdjustFixedLookAtTargetBase> Pack(FlatBufferBuilder builder, IAdjustFixedLookAtTargetBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAdjustFixedLookAtTargetBase(builder, _o.Type);
	}
}
