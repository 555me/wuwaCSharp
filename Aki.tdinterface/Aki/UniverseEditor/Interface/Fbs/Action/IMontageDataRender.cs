using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMontageDataRender : IFlatbufferObject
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

	public IMontageParam? BaseMontage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool EndLoopingMontage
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

	public bool EndMontageDirectly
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

	public bool StartFromLoop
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

	public IMontageParam? OverlayMontage
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int FxEmoteLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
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

	public static IMontageDataRender GetRootAsIMontageDataRender(ByteBuffer _bb)
	{
		return GetRootAsIMontageDataRender(_bb, default);
	}

	public static IMontageDataRender GetRootAsIMontageDataRender(ByteBuffer _bb, IMontageDataRender obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMontageDataRender __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorFxEmotePlay? FxEmote(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return default(IActorFxEmotePlay).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMontageDataRender> CreateIMontageDataRender(FlatBufferBuilder builder, int ActorIndex = 0, Offset<IMontageParam> BaseMontageOffset = default(Offset<IMontageParam>), bool EndLoopingMontage = false, bool EndMontageDirectly = false, bool StartFromLoop = false, Offset<IMontageParam> OverlayMontageOffset = default(Offset<IMontageParam>), int FaceExpressionId = 0, bool KeepFaceExpression = false, float DelayTime = 0f, VectorOffset FxEmoteOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddFxEmote(builder, FxEmoteOffset);
		AddDelayTime(builder, DelayTime);
		AddFaceExpressionId(builder, FaceExpressionId);
		AddOverlayMontage(builder, OverlayMontageOffset);
		AddBaseMontage(builder, BaseMontageOffset);
		AddActorIndex(builder, ActorIndex);
		AddNullMask(builder, NullMask);
		AddKeepFaceExpression(builder, KeepFaceExpression);
		AddStartFromLoop(builder, StartFromLoop);
		AddEndMontageDirectly(builder, EndMontageDirectly);
		AddEndLoopingMontage(builder, EndLoopingMontage);
		return EndIMontageDataRender(builder);
	}

	public static void StartIMontageDataRender(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddBaseMontage(FlatBufferBuilder builder, Offset<IMontageParam> baseMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, baseMontageOffset.Value, 0);
	}

	public static void AddEndLoopingMontage(FlatBufferBuilder builder, bool endLoopingMontage)
	{
		builder.AddBool(2, endLoopingMontage, false);
	}

	public static void AddEndMontageDirectly(FlatBufferBuilder builder, bool endMontageDirectly)
	{
		builder.AddBool(3, endMontageDirectly, false);
	}

	public static void AddStartFromLoop(FlatBufferBuilder builder, bool startFromLoop)
	{
		builder.AddBool(4, startFromLoop, false);
	}

	public static void AddOverlayMontage(FlatBufferBuilder builder, Offset<IMontageParam> overlayMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, overlayMontageOffset.Value, 0);
	}

	public static void AddFaceExpressionId(FlatBufferBuilder builder, int faceExpressionId)
	{
		builder.AddInt(6, faceExpressionId, 0);
	}

	public static void AddKeepFaceExpression(FlatBufferBuilder builder, bool keepFaceExpression)
	{
		builder.AddBool(7, keepFaceExpression, false);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(8, delayTime, 0.0);
	}

	public static void AddFxEmote(FlatBufferBuilder builder, VectorOffset fxEmoteOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, fxEmoteOffset.Value, 0);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IMontageDataRender> EndIMontageDataRender(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMontageDataRender>(builder.EndTable());
	}

	public IMontageDataRenderT UnPack()
	{
		IMontageDataRenderT montageDataRenderT = new IMontageDataRenderT();
		UnPackTo(montageDataRenderT);
		return montageDataRenderT;
	}

	public void UnPackTo(IMontageDataRenderT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.BaseMontage = (BaseMontage.HasValue ? BaseMontage.Value.UnPack() : null);
		_o.EndLoopingMontage = EndLoopingMontage;
		_o.EndMontageDirectly = EndMontageDirectly;
		_o.StartFromLoop = StartFromLoop;
		_o.OverlayMontage = (OverlayMontage.HasValue ? OverlayMontage.Value.UnPack() : null);
		_o.FaceExpressionId = FaceExpressionId;
		_o.KeepFaceExpression = KeepFaceExpression;
		_o.DelayTime = DelayTime;
		_o.FxEmote = new List<IActorFxEmotePlayT>();
		for (int i = 0; i < FxEmoteLength; i++)
		{
			_o.FxEmote.Add(FxEmote(i).HasValue ? FxEmote(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMontageDataRender> Pack(FlatBufferBuilder builder, IMontageDataRenderT _o)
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
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageParam> baseMontageOffset = ((_o.BaseMontage == null) ? default(Offset<IMontageParam>) : IMontageParam.Pack(builder, _o.BaseMontage));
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
		return CreateIMontageDataRender(builder, _o.ActorIndex, baseMontageOffset, _o.EndLoopingMontage, _o.EndMontageDirectly, _o.StartFromLoop, overlayMontageOffset, _o.FaceExpressionId, _o.KeepFaceExpression, _o.DelayTime, fxEmoteOffset, _o.NullMask);
	}
}
