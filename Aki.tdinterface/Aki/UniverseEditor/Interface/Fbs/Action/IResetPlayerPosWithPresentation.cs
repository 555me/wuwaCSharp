using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerPosWithPresentation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IResetPresentationFailure? Presentation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IResetPresentationFailure).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TResetPosType ResetPosConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TResetPosType.NONE;
			}
			return (TResetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool NeedWaitResetPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetPlayerPosWithPresentation GetRootAsIResetPlayerPosWithPresentation(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerPosWithPresentation(_bb, default);
	}

	public static IResetPlayerPosWithPresentation GetRootAsIResetPlayerPosWithPresentation(ByteBuffer _bb, IResetPlayerPosWithPresentation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerPosWithPresentation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ResetPosConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IResetPosByPosEntity ResetPosConfigAsIResetPosByPosEntity()
	{
		return this.ResetPosConfig<IResetPosByPosEntity>().Value;
	}

	public IResetPosByResetPoint ResetPosConfigAsIResetPosByResetPoint()
	{
		return this.ResetPosConfig<IResetPosByResetPoint>().Value;
	}

	public static Offset<IResetPlayerPosWithPresentation> CreateIResetPlayerPosWithPresentation(FlatBufferBuilder builder, Offset<IResetPresentationFailure> PresentationOffset = default(Offset<IResetPresentationFailure>), TResetPosType ResetPosConfig_type = TResetPosType.NONE, int ResetPosConfigOffset = 0, bool NeedWaitResetPos = false, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddResetPosConfig(builder, ResetPosConfigOffset);
		AddPresentation(builder, PresentationOffset);
		AddNullMask(builder, NullMask);
		AddNeedWaitResetPos(builder, NeedWaitResetPos);
		AddResetPosConfigType(builder, ResetPosConfig_type);
		return EndIResetPlayerPosWithPresentation(builder);
	}

	public static void StartIResetPlayerPosWithPresentation(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddPresentation(FlatBufferBuilder builder, Offset<IResetPresentationFailure> presentationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, presentationOffset.Value, 0);
	}

	public static void AddResetPosConfigType(FlatBufferBuilder builder, TResetPosType resetPosConfigType)
	{
		builder.AddByte(1, (byte)resetPosConfigType, (byte)0);
	}

	public static void AddResetPosConfig(FlatBufferBuilder builder, int resetPosConfigOffset)
	{
		builder.AddOffset(2, resetPosConfigOffset, 0);
	}

	public static void AddNeedWaitResetPos(FlatBufferBuilder builder, bool needWaitResetPos)
	{
		builder.AddBool(3, needWaitResetPos, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IResetPlayerPosWithPresentation> EndIResetPlayerPosWithPresentation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetPlayerPosWithPresentation>(builder.EndTable());
	}

	public IResetPlayerPosWithPresentationT UnPack()
	{
		IResetPlayerPosWithPresentationT resetPlayerPosWithPresentationT = new IResetPlayerPosWithPresentationT();
		UnPackTo(resetPlayerPosWithPresentationT);
		return resetPlayerPosWithPresentationT;
	}

	public void UnPackTo(IResetPlayerPosWithPresentationT _o)
	{
		_o.Presentation = (Presentation.HasValue ? Presentation.Value.UnPack() : null);
		_o.ResetPosConfig = new TResetPosTypeUnion();
		_o.ResetPosConfig.Type = ResetPosConfigType;
		switch (ResetPosConfigType)
		{
		case TResetPosType.IResetPosByPosEntity:
			_o.ResetPosConfig.Value = (this.ResetPosConfig<IResetPosByPosEntity>().HasValue ? this.ResetPosConfig<IResetPosByPosEntity>().Value.UnPack() : null);
			break;
		case TResetPosType.IResetPosByResetPoint:
			_o.ResetPosConfig.Value = (this.ResetPosConfig<IResetPosByResetPoint>().HasValue ? this.ResetPosConfig<IResetPosByResetPoint>().Value.UnPack() : null);
			break;
		}
		_o.NeedWaitResetPos = NeedWaitResetPos;
		_o.NullMask = NullMask;
	}

	public static Offset<IResetPlayerPosWithPresentation> Pack(FlatBufferBuilder builder, IResetPlayerPosWithPresentationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IResetPresentationFailure> presentationOffset = ((_o.Presentation == null) ? default(Offset<IResetPresentationFailure>) : IResetPresentationFailure.Pack(builder, _o.Presentation));
		TResetPosType resetPosConfig_type = ((_o.ResetPosConfig != null) ? _o.ResetPosConfig.Type : TResetPosType.NONE);
		int resetPosConfigOffset = ((_o.ResetPosConfig != null) ? TResetPosTypeUnion.Pack(builder, _o.ResetPosConfig) : 0);
		return CreateIResetPlayerPosWithPresentation(builder, presentationOffset, resetPosConfig_type, resetPosConfigOffset, _o.NeedWaitResetPos, _o.NullMask);
	}
}
