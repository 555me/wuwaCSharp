using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITimeScaledPhotograph : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ETimeScaledPhotographTip ViewFinderTip
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ETimeScaledPhotographTip.NoTip;
			}
			return (ETimeScaledPhotographTip)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPhotographCondition? PhotographCondition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPhotographCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICameraCondition? CameraCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ICameraCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScaledPhotograph GetRootAsITimeScaledPhotograph(ByteBuffer _bb)
	{
		return GetRootAsITimeScaledPhotograph(_bb, default);
	}

	public static ITimeScaledPhotograph GetRootAsITimeScaledPhotograph(ByteBuffer _bb, ITimeScaledPhotograph obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScaledPhotograph __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScaledPhotograph> CreateITimeScaledPhotograph(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), ETimeScaledPhotographTip ViewFinderTip = ETimeScaledPhotographTip.NoTip, Offset<IPhotographCondition> PhotographConditionOffset = default(Offset<IPhotographCondition>), Offset<ICameraCondition> CameraConditionOffset = default(Offset<ICameraCondition>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCameraCondition(builder, CameraConditionOffset);
		AddPhotographCondition(builder, PhotographConditionOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddViewFinderTip(builder, ViewFinderTip);
		AddType(builder, Type);
		return EndITimeScaledPhotograph(builder);
	}

	public static void StartITimeScaledPhotograph(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddViewFinderTip(FlatBufferBuilder builder, ETimeScaledPhotographTip viewFinderTip)
	{
		builder.AddByte(2, (byte)viewFinderTip, (byte)0);
	}

	public static void AddPhotographCondition(FlatBufferBuilder builder, Offset<IPhotographCondition> photographConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, photographConditionOffset.Value, 0);
	}

	public static void AddCameraCondition(FlatBufferBuilder builder, Offset<ICameraCondition> cameraConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, cameraConditionOffset.Value, 0);
	}

	public static Offset<ITimeScaledPhotograph> EndITimeScaledPhotograph(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScaledPhotograph>(builder.EndTable());
	}

	public ITimeScaledPhotographT UnPack()
	{
		ITimeScaledPhotographT timeScaledPhotographT = new ITimeScaledPhotographT();
		UnPackTo(timeScaledPhotographT);
		return timeScaledPhotographT;
	}

	public void UnPackTo(ITimeScaledPhotographT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.ViewFinderTip = ViewFinderTip;
		_o.PhotographCondition = (PhotographCondition.HasValue ? PhotographCondition.Value.UnPack() : null);
		_o.CameraCondition = (CameraCondition.HasValue ? CameraCondition.Value.UnPack() : null);
	}

	public static Offset<ITimeScaledPhotograph> Pack(FlatBufferBuilder builder, ITimeScaledPhotographT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<IPhotographCondition> photographConditionOffset = ((_o.PhotographCondition == null) ? default(Offset<IPhotographCondition>) : IPhotographCondition.Pack(builder, _o.PhotographCondition));
		Offset<ICameraCondition> cameraConditionOffset = ((_o.CameraCondition == null) ? default(Offset<ICameraCondition>) : ICameraCondition.Pack(builder, _o.CameraCondition));
		return CreateITimeScaledPhotograph(builder, _o.Type, preConditionsOffset, _o.ViewFinderTip, photographConditionOffset, cameraConditionOffset);
	}
}
