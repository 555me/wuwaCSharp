using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBlendAnim : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlayerBlendAnimTarget? Target
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayerBlendAnimTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TBlendAnimType BlendTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TBlendAnimType.NONE;
			}
			return (TBlendAnimType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetBlendAnim GetRootAsISetBlendAnim(ByteBuffer _bb)
	{
		return GetRootAsISetBlendAnim(_bb, default);
	}

	public static ISetBlendAnim GetRootAsISetBlendAnim(ByteBuffer _bb, ISetBlendAnim obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBlendAnim __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BlendType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISetAnimSequenceBlendAnimType BlendTypeAsISetAnimSequenceBlendAnimType()
	{
		return this.BlendType<ISetAnimSequenceBlendAnimType>().Value;
	}

	public ISetStateMachineBlendAnimType BlendTypeAsISetStateMachineBlendAnimType()
	{
		return this.BlendType<ISetStateMachineBlendAnimType>().Value;
	}

	public static Offset<ISetBlendAnim> CreateISetBlendAnim(FlatBufferBuilder builder, Offset<IPlayerBlendAnimTarget> TargetOffset = default(Offset<IPlayerBlendAnimTarget>), TBlendAnimType BlendType_type = TBlendAnimType.NONE, int BlendTypeOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBlendType(builder, BlendTypeOffset);
		AddTarget(builder, TargetOffset);
		AddBlendTypeType(builder, BlendType_type);
		return EndISetBlendAnim(builder);
	}

	public static void StartISetBlendAnim(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddTarget(FlatBufferBuilder builder, Offset<IPlayerBlendAnimTarget> targetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetOffset.Value, 0);
	}

	public static void AddBlendTypeType(FlatBufferBuilder builder, TBlendAnimType blendTypeType)
	{
		builder.AddByte(1, (byte)blendTypeType, (byte)0);
	}

	public static void AddBlendType(FlatBufferBuilder builder, int blendTypeOffset)
	{
		builder.AddOffset(2, blendTypeOffset, 0);
	}

	public static Offset<ISetBlendAnim> EndISetBlendAnim(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetBlendAnim>(builder.EndTable());
	}

	public ISetBlendAnimT UnPack()
	{
		ISetBlendAnimT setBlendAnimT = new ISetBlendAnimT();
		UnPackTo(setBlendAnimT);
		return setBlendAnimT;
	}

	public void UnPackTo(ISetBlendAnimT _o)
	{
		_o.Target = (Target.HasValue ? Target.Value.UnPack() : null);
		_o.BlendType = new TBlendAnimTypeUnion();
		_o.BlendType.Type = BlendTypeType;
		switch (BlendTypeType)
		{
		case TBlendAnimType.ISetAnimSequenceBlendAnimType:
			_o.BlendType.Value = (this.BlendType<ISetAnimSequenceBlendAnimType>().HasValue ? this.BlendType<ISetAnimSequenceBlendAnimType>().Value.UnPack() : null);
			break;
		case TBlendAnimType.ISetStateMachineBlendAnimType:
			_o.BlendType.Value = (this.BlendType<ISetStateMachineBlendAnimType>().HasValue ? this.BlendType<ISetStateMachineBlendAnimType>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISetBlendAnim> Pack(FlatBufferBuilder builder, ISetBlendAnimT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayerBlendAnimTarget> targetOffset = ((_o.Target == null) ? default(Offset<IPlayerBlendAnimTarget>) : IPlayerBlendAnimTarget.Pack(builder, _o.Target));
		TBlendAnimType blendType_type = ((_o.BlendType != null) ? _o.BlendType.Type : TBlendAnimType.NONE);
		int blendTypeOffset = ((_o.BlendType != null) ? TBlendAnimTypeUnion.Pack(builder, _o.BlendType) : 0);
		return CreateISetBlendAnim(builder, targetOffset, blendType_type, blendTypeOffset);
	}
}
