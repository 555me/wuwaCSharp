using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlidePerformStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TCommonTarget SlideTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TCommonTarget.NONE;
			}
			return (TCommonTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SlideEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ISlopeSlidePerformStart? SlidePerformConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISlopeSlidePerformStart).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlidePerformStart GetRootAsISlidePerformStart(ByteBuffer _bb)
	{
		return GetRootAsISlidePerformStart(_bb, default);
	}

	public static ISlidePerformStart GetRootAsISlidePerformStart(ByteBuffer _bb, ISlidePerformStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlidePerformStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SlideTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterTarget SlideTargetAsIAssistCharacterTarget()
	{
		return this.SlideTarget<IAssistCharacterTarget>().Value;
	}

	public IPlayerTarget SlideTargetAsIPlayerTarget()
	{
		return this.SlideTarget<IPlayerTarget>().Value;
	}

	public static Offset<ISlidePerformStart> CreateISlidePerformStart(FlatBufferBuilder builder, TCommonTarget SlideTarget_type = TCommonTarget.NONE, int SlideTargetOffset = 0, int SlideEntityId = 0, Offset<ISlopeSlidePerformStart> SlidePerformConfigOffset = default(Offset<ISlopeSlidePerformStart>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSlidePerformConfig(builder, SlidePerformConfigOffset);
		AddSlideEntityId(builder, SlideEntityId);
		AddSlideTarget(builder, SlideTargetOffset);
		AddSlideTargetType(builder, SlideTarget_type);
		return EndISlidePerformStart(builder);
	}

	public static void StartISlidePerformStart(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddSlideTargetType(FlatBufferBuilder builder, TCommonTarget slideTargetType)
	{
		builder.AddByte(0, (byte)slideTargetType, (byte)0);
	}

	public static void AddSlideTarget(FlatBufferBuilder builder, int slideTargetOffset)
	{
		builder.AddOffset(1, slideTargetOffset, 0);
	}

	public static void AddSlideEntityId(FlatBufferBuilder builder, int slideEntityId)
	{
		builder.AddInt(2, slideEntityId, 0);
	}

	public static void AddSlidePerformConfig(FlatBufferBuilder builder, Offset<ISlopeSlidePerformStart> slidePerformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, slidePerformConfigOffset.Value, 0);
	}

	public static Offset<ISlidePerformStart> EndISlidePerformStart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlidePerformStart>(builder.EndTable());
	}

	public ISlidePerformStartT UnPack()
	{
		ISlidePerformStartT slidePerformStartT = new ISlidePerformStartT();
		UnPackTo(slidePerformStartT);
		return slidePerformStartT;
	}

	public void UnPackTo(ISlidePerformStartT _o)
	{
		_o.SlideTarget = new TCommonTargetUnion();
		_o.SlideTarget.Type = SlideTargetType;
		switch (SlideTargetType)
		{
		case TCommonTarget.IAssistCharacterTarget:
			_o.SlideTarget.Value = (this.SlideTarget<IAssistCharacterTarget>().HasValue ? this.SlideTarget<IAssistCharacterTarget>().Value.UnPack() : null);
			break;
		case TCommonTarget.IPlayerTarget:
			_o.SlideTarget.Value = (this.SlideTarget<IPlayerTarget>().HasValue ? this.SlideTarget<IPlayerTarget>().Value.UnPack() : null);
			break;
		}
		_o.SlideEntityId = SlideEntityId;
		_o.SlidePerformConfig = (SlidePerformConfig.HasValue ? SlidePerformConfig.Value.UnPack() : null);
	}

	public static Offset<ISlidePerformStart> Pack(FlatBufferBuilder builder, ISlidePerformStartT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCommonTarget slideTarget_type = ((_o.SlideTarget != null) ? _o.SlideTarget.Type : TCommonTarget.NONE);
		int slideTargetOffset = ((_o.SlideTarget != null) ? TCommonTargetUnion.Pack(builder, _o.SlideTarget) : 0);
		Offset<ISlopeSlidePerformStart> slidePerformConfigOffset = ((_o.SlidePerformConfig == null) ? default(Offset<ISlopeSlidePerformStart>) : ISlopeSlidePerformStart.Pack(builder, _o.SlidePerformConfig));
		return CreateISlidePerformStart(builder, slideTarget_type, slideTargetOffset, _o.SlideEntityId, slidePerformConfigOffset);
	}
}
