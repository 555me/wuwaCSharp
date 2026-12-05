using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGazeNextPointAfterInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IGazeCondition? GazeCondition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IGazeCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGazePerformance? GazePerformance
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGazePerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGazeNextPointAfterInteract GetRootAsIGazeNextPointAfterInteract(ByteBuffer _bb)
	{
		return GetRootAsIGazeNextPointAfterInteract(_bb, default);
	}

	public static IGazeNextPointAfterInteract GetRootAsIGazeNextPointAfterInteract(ByteBuffer _bb, IGazeNextPointAfterInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGazeNextPointAfterInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGazeNextPointAfterInteract> CreateIGazeNextPointAfterInteract(FlatBufferBuilder builder, Offset<IGazeCondition> GazeConditionOffset = default(Offset<IGazeCondition>), Offset<IGazePerformance> GazePerformanceOffset = default(Offset<IGazePerformance>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGazePerformance(builder, GazePerformanceOffset);
		AddGazeCondition(builder, GazeConditionOffset);
		return EndIGazeNextPointAfterInteract(builder);
	}

	public static void StartIGazeNextPointAfterInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGazeCondition(FlatBufferBuilder builder, Offset<IGazeCondition> gazeConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gazeConditionOffset.Value, 0);
	}

	public static void AddGazePerformance(FlatBufferBuilder builder, Offset<IGazePerformance> gazePerformanceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gazePerformanceOffset.Value, 0);
	}

	public static Offset<IGazeNextPointAfterInteract> EndIGazeNextPointAfterInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGazeNextPointAfterInteract>(builder.EndTable());
	}

	public IGazeNextPointAfterInteractT UnPack()
	{
		IGazeNextPointAfterInteractT gazeNextPointAfterInteractT = new IGazeNextPointAfterInteractT();
		UnPackTo(gazeNextPointAfterInteractT);
		return gazeNextPointAfterInteractT;
	}

	public void UnPackTo(IGazeNextPointAfterInteractT _o)
	{
		_o.GazeCondition = (GazeCondition.HasValue ? GazeCondition.Value.UnPack() : null);
		_o.GazePerformance = (GazePerformance.HasValue ? GazePerformance.Value.UnPack() : null);
	}

	public static Offset<IGazeNextPointAfterInteract> Pack(FlatBufferBuilder builder, IGazeNextPointAfterInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGazeCondition> gazeConditionOffset = ((_o.GazeCondition == null) ? default(Offset<IGazeCondition>) : IGazeCondition.Pack(builder, _o.GazeCondition));
		Offset<IGazePerformance> gazePerformanceOffset = ((_o.GazePerformance == null) ? default(Offset<IGazePerformance>) : IGazePerformance.Pack(builder, _o.GazePerformance));
		return CreateIGazeNextPointAfterInteract(builder, gazeConditionOffset, gazePerformanceOffset);
	}
}
