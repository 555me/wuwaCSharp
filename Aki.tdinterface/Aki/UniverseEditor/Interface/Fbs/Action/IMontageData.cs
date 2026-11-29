using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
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

	public int MontageId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsAbpMontage
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLoop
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

	public bool KeepPose
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool EndLoopingMontage
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool EndMontageDirectly
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool StartFromLoop
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IMontageParam? OverlayMontage
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FaceExpressionId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool KeepFaceExpression
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int FxEmoteLength
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMontageData GetRootAsIMontageData(ByteBuffer _bb)
	{
		return GetRootAsIMontageData(_bb, default);
	}

	public static IMontageData GetRootAsIMontageData(ByteBuffer _bb, IMontageData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorFxEmotePlay? FxEmote(int j)
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFxEmotePlay).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMontageData> CreateIMontageData(FlatBufferBuilder builder, int ActorIndex = 0, int MontageId = 0, bool IsAbpMontage = false, bool IsLoop = false, bool KeepPose = false, float DelayTime = 0f, bool EndLoopingMontage = false, bool EndMontageDirectly = false, bool StartFromLoop = false, Offset<IMontageParam> OverlayMontageOffset = default(Offset<IMontageParam>), int FaceExpressionId = 0, bool KeepFaceExpression = false, VectorOffset FxEmoteOffset = default(VectorOffset), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddFxEmote(builder, FxEmoteOffset);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddOverlayMontage(builder, OverlayMontageOffset);
		AddDelayTime(builder, DelayTime);
		AddMontageId(builder, MontageId);
		AddActorIndex(builder, ActorIndex);
		AddNullMask(builder, NullMask);
		AddKeepFaceExpression(builder, KeepFaceExpression);
		AddStartFromLoop(builder, StartFromLoop);
		AddEndMontageDirectly(builder, EndMontageDirectly);
		AddEndLoopingMontage(builder, EndLoopingMontage);
		AddKeepPose(builder, KeepPose);
		AddIsLoop(builder, IsLoop);
		AddIsAbpMontage(builder, IsAbpMontage);
		return EndIMontageData(builder);
	}

	public static void StartIMontageData(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddMontageId(FlatBufferBuilder builder, int montageId)
	{
		builder.AddInt(1, montageId, 0);
	}

	public static void AddIsAbpMontage(FlatBufferBuilder builder, bool isAbpMontage)
	{
		builder.AddBool(2, isAbpMontage, false);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(3, isLoop, false);
	}

	public static void AddKeepPose(FlatBufferBuilder builder, bool keepPose)
	{
		builder.AddBool(4, keepPose, false);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(5, delayTime, 0.0);
	}

	public static void AddEndLoopingMontage(FlatBufferBuilder builder, bool endLoopingMontage)
	{
		builder.AddBool(6, endLoopingMontage, false);
	}

	public static void AddEndMontageDirectly(FlatBufferBuilder builder, bool endMontageDirectly)
	{
		builder.AddBool(7, endMontageDirectly, false);
	}

	public static void AddStartFromLoop(FlatBufferBuilder builder, bool startFromLoop)
	{
		builder.AddBool(8, startFromLoop, false);
	}

	public static void AddOverlayMontage(FlatBufferBuilder builder, Offset<IMontageParam> overlayMontageOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, overlayMontageOffset.Value, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(10, faceExpressionId, 0);
	}

	public static void AddKeepFaceExpression(FlatBufferBuilder builder, bool keepFaceExpression)
	{
		builder.AddBool(11, keepFaceExpression, false);
	}

	public static void AddFxEmote(FlatBufferBuilder builder, VectorOffset fxEmoteOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, fxEmoteOffset.Value, 0);
	}

	public static VectorOffset CreateFxEmoteVector(FlatBufferBuilder builder, Offset<IActorFxEmotePlay>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFxEmoteVectorBlock(FlatBufferBuilder builder, Offset<IActorFxEmotePlay>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorFxEmotePlay>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFxEmoteVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorFxEmotePlay>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorFxEmotePlay>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFxEmoteVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorFxEmotePlay>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFxEmoteVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(13, nullMask, (ushort)0);
	}

	public static Offset<IMontageData> EndIMontageData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageData>(builder.EndTable());
	}

	public IMontageDataT UnPack()
	{
		IMontageDataT montageDataT = new IMontageDataT();
		UnPackTo(montageDataT);
		return montageDataT;
	}

	public void UnPackTo(IMontageDataT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.MontageId = MontageId;
		_o.IsAbpMontage = IsAbpMontage;
		_o.IsLoop = IsLoop;
		_o.KeepPose = KeepPose;
		_o.DelayTime = DelayTime;
		_o.EndLoopingMontage = EndLoopingMontage;
		_o.EndMontageDirectly = EndMontageDirectly;
		_o.StartFromLoop = StartFromLoop;
		_o.OverlayMontage = (OverlayMontage.HasValue ? OverlayMontage.Value.UnPack() : null);
		_o.FaceExpressionId = FaceExpressionId;
		_o.KeepFaceExpression = KeepFaceExpression;
		_o.FxEmote = new List<IActorFxEmotePlayT>();
		for (int i = 0; i < FxEmoteLength; i++)
		{
			_o.FxEmote.Add(FxEmote(i).HasValue ? FxEmote(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMontageData> Pack(FlatBufferBuilder builder, IMontageDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageParam> overlayMontageOffset = ((_o.OverlayMontage == null) ? default(Offset<IMontageParam>) : IMontageParam.Pack(builder, _o.OverlayMontage));
		VectorOffset fxEmoteOffset = default;
		if (_o.FxEmote != null)
		{
			Offset<IActorFxEmotePlay>[] array = new Offset<IActorFxEmotePlay>[_o.FxEmote.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorFxEmotePlay.Pack(builder, _o.FxEmote[i]);
			}
			fxEmoteOffset = CreateFxEmoteVector(builder, array);
		}
		return CreateIMontageData(builder, _o.ActorIndex, _o.MontageId, _o.IsAbpMontage, _o.IsLoop, _o.KeepPose, _o.DelayTime, _o.EndLoopingMontage, _o.EndMontageDirectly, _o.StartFromLoop, overlayMontageOffset, _o.FaceExpressionId, _o.KeepFaceExpression, fxEmoteOffset, _o.NullMask);
	}
}
