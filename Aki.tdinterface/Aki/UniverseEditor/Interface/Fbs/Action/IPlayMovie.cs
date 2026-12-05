using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayMovie : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string VideoName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IMovieBackgroundFadeData? BackgroundFade
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IMovieBackgroundFadeData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public IMp4UiReplaceMaterial? ProgramSpecialConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMp4UiReplaceMaterial).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Mp4FadeOutTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Mp4FadeInTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float BlackBorderFadeOutTime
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

	public int Mp4FrameEventsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISetBlendAnim? Mp4BlendAnim
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ISetBlendAnim).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IPlayMovie GetRootAsIPlayMovie(ByteBuffer _bb)
	{
		return GetRootAsIPlayMovie(_bb, default);
	}

	public static IPlayMovie GetRootAsIPlayMovie(ByteBuffer _bb, IPlayMovie obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayMovie __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVideoNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetVideoNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IMp4FrameEvent? Mp4FrameEvents(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IMp4FrameEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPlayMovie> CreateIPlayMovie(FlatBufferBuilder builder, StringOffset VideoNameOffset = default(StringOffset), IMovieBackgroundFadeDataT BackgroundFade = null, Offset<IMp4UiReplaceMaterial> ProgramSpecialConfigOffset = default(Offset<IMp4UiReplaceMaterial>), float Mp4FadeOutTime = 0f, float Mp4FadeInTime = 0f, float BlackBorderFadeOutTime = 0f, VectorOffset Mp4FrameEventsOffset = default(VectorOffset), Offset<ISetBlendAnim> Mp4BlendAnimOffset = default(Offset<ISetBlendAnim>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddMp4BlendAnim(builder, Mp4BlendAnimOffset);
		AddMp4FrameEvents(builder, Mp4FrameEventsOffset);
		AddBlackBorderFadeOutTime(builder, BlackBorderFadeOutTime);
		AddMp4FadeInTime(builder, Mp4FadeInTime);
		AddMp4FadeOutTime(builder, Mp4FadeOutTime);
		AddProgramSpecialConfig(builder, ProgramSpecialConfigOffset);
		AddBackgroundFade(builder, IMovieBackgroundFadeData.Pack(builder, BackgroundFade));
		AddVideoName(builder, VideoNameOffset);
		AddNullMask(builder, NullMask);
		return EndIPlayMovie(builder);
	}

	public static void StartIPlayMovie(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddVideoName(FlatBufferBuilder builder, StringOffset videoNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, videoNameOffset.Value, 0);
	}

	public static void AddBackgroundFade(FlatBufferBuilder builder, Offset<IMovieBackgroundFadeData> backgroundFadeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(1, backgroundFadeOffset.Value, 0);
	}

	public static void AddProgramSpecialConfig(FlatBufferBuilder builder, Offset<IMp4UiReplaceMaterial> programSpecialConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, programSpecialConfigOffset.Value, 0);
	}

	public static void AddMp4FadeOutTime(FlatBufferBuilder builder, float mp4FadeOutTime)
	{
		builder.AddFloat(3, mp4FadeOutTime, 0.0);
	}

	public static void AddMp4FadeInTime(FlatBufferBuilder builder, float mp4FadeInTime)
	{
		builder.AddFloat(4, mp4FadeInTime, 0.0);
	}

	public static void AddBlackBorderFadeOutTime(FlatBufferBuilder builder, float blackBorderFadeOutTime)
	{
		builder.AddFloat(5, blackBorderFadeOutTime, 0.0);
	}

	public static void AddMp4FrameEvents(FlatBufferBuilder builder, VectorOffset mp4FrameEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, mp4FrameEventsOffset.Value, 0);
	}

	public static VectorOffset CreateMp4FrameEventsVector(FlatBufferBuilder builder, Offset<IMp4FrameEvent>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4FrameEventsVectorBlock(FlatBufferBuilder builder, Offset<IMp4FrameEvent>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMp4FrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4FrameEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMp4FrameEvent>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMp4FrameEvent>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4FrameEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMp4FrameEvent>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMp4FrameEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddMp4BlendAnim(FlatBufferBuilder builder, Offset<ISetBlendAnim> mp4BlendAnimOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, mp4BlendAnimOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IPlayMovie> EndIPlayMovie(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayMovie>(builder.EndTable());
	}

	public IPlayMovieT UnPack()
	{
		IPlayMovieT playMovieT = new IPlayMovieT();
		UnPackTo(playMovieT);
		return playMovieT;
	}

	public void UnPackTo(IPlayMovieT _o)
	{
		_o.VideoName = VideoName;
		_o.BackgroundFade = (BackgroundFade.HasValue ? BackgroundFade.Value.UnPack() : null);
		_o.ProgramSpecialConfig = (ProgramSpecialConfig.HasValue ? ProgramSpecialConfig.Value.UnPack() : null);
		_o.Mp4FadeOutTime = Mp4FadeOutTime;
		_o.Mp4FadeInTime = Mp4FadeInTime;
		_o.BlackBorderFadeOutTime = BlackBorderFadeOutTime;
		_o.Mp4FrameEvents = new List<IMp4FrameEventT>();
		for (int i = 0; i < Mp4FrameEventsLength; i++)
		{
			_o.Mp4FrameEvents.Add(Mp4FrameEvents(i).HasValue ? Mp4FrameEvents(i).Value.UnPack() : null);
		}
		_o.Mp4BlendAnim = (Mp4BlendAnim.HasValue ? Mp4BlendAnim.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayMovie> Pack(FlatBufferBuilder builder, IPlayMovieT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset videoNameOffset = ((_o.VideoName == null) ? default(StringOffset) : builder.CreateString(_o.VideoName));
		Offset<IMp4UiReplaceMaterial> programSpecialConfigOffset = ((_o.ProgramSpecialConfig == null) ? default(Offset<IMp4UiReplaceMaterial>) : IMp4UiReplaceMaterial.Pack(builder, _o.ProgramSpecialConfig));
		VectorOffset mp4FrameEventsOffset = default;
		if (_o.Mp4FrameEvents != null)
		{
			Offset<IMp4FrameEvent>[] array = new Offset<IMp4FrameEvent>[_o.Mp4FrameEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMp4FrameEvent.Pack(builder, _o.Mp4FrameEvents[i]);
			}
			mp4FrameEventsOffset = CreateMp4FrameEventsVector(builder, array);
		}
		Offset<ISetBlendAnim> mp4BlendAnimOffset = ((_o.Mp4BlendAnim == null) ? default(Offset<ISetBlendAnim>) : ISetBlendAnim.Pack(builder, _o.Mp4BlendAnim));
		return CreateIPlayMovie(builder, videoNameOffset, _o.BackgroundFade, programSpecialConfigOffset, _o.Mp4FadeOutTime, _o.Mp4FadeInTime, _o.BlackBorderFadeOutTime, mp4FrameEventsOffset, mp4BlendAnimOffset, _o.NullMask);
	}
}
