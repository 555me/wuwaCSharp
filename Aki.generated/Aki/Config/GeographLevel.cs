using System;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct GeographLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int ActivityId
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

	public string Title
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Message
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Dialogue
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int Chapter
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

	public int UnLockDay
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Difficulty
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardDrop
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapId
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

	public int HintUnlockGuessCountsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string TargetPhotoAssetPath
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TargetThumbnailPath
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int HintPhotoRectsLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int HintBubbleScalesLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CrosshairMoveBoxLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float MapZoomMin
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MapZoomMax
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 1f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TargetPhotoYaw
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IntVector2D? DefaultOpenPoint
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IntVector2D).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int HIntCircleFrequency
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CenterLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RadiusLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AreaId
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IntVector2D? BubbleFrame
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return default(IntVector2D).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static GeographLevel GetRootAsGeographLevel(ByteBuffer _bb)
	{
		return GetRootAsGeographLevel(_bb, default);
	}

	public static GeographLevel GetRootAsGeographLevel(ByteBuffer _bb, GeographLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public GeographLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTitleBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTitleArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(10) ?? Array.Empty<byte>();
	}

	public Span<byte> GetMessageBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMessageArray()
	{
		return __p.__vector_as_array<byte>(12) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDialogueBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetDialogueArray()
	{
		return __p.__vector_as_array<byte>(14) ?? Array.Empty<byte>();
	}

	public int HintUnlockGuessCounts(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHintUnlockGuessCountsBytes()
	{
		return __p.__vector_as_span<int>(26, 4);
	}

	public int[] GetHintUnlockGuessCountsArray()
	{
		return __p.__vector_as_array<int>(26) ?? Array.Empty<int>();
	}

	public Span<byte> GetTargetPhotoAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetTargetPhotoAssetPathArray()
	{
		return __p.__vector_as_array<byte>(28) ?? Array.Empty<byte>();
	}

	public Span<byte> GetTargetThumbnailPathBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetTargetThumbnailPathArray()
	{
		return __p.__vector_as_array<byte>(30) ?? Array.Empty<byte>();
	}

	public IntVector2D? HintPhotoRects(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public float HintBubbleScales(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return 0f;
		}
		return __p.bb.GetFloat(__p.__vector(num) + j * 4);
	}

	public Span<float> GetHintBubbleScalesBytes()
	{
		return __p.__vector_as_span<float>(34, 4);
	}

	public float[] GetHintBubbleScalesArray()
	{
		return __p.__vector_as_array<float>(34) ?? Array.Empty<float>();
	}

	public IntVector2D? CrosshairMoveBox(int j)
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IntVector2D? Center(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		return default(IntVector2D).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int Radius(int j)
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRadiusBytes()
	{
		return __p.__vector_as_span<int>(50, 4);
	}

	public int[] GetRadiusArray()
	{
		return __p.__vector_as_array<int>(50) ?? Array.Empty<int>();
	}

	public IntVector2D[] Center()
	{
		return CenterIter().ToArray();
	}

	public IEnumerable<IntVector2D> CenterIter()
	{
		int length = CenterLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = Center(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}

	public IntVector2D[] CrosshairMoveBox()
	{
		return CrosshairMoveBoxIter().ToArray();
	}

	public IEnumerable<IntVector2D> CrosshairMoveBoxIter()
	{
		int length = CrosshairMoveBoxLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = CrosshairMoveBox(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}

	public float[] HintBubbleScales()
	{
		return GetHintBubbleScalesArray();
	}

	public IEnumerable<float> HintBubbleScalesIter()
	{
		int length = HintBubbleScalesLength;
		for (int i = 0; i < length; i++)
		{
			yield return HintBubbleScales(i);
		}
	}

	public IntVector2D[] HintPhotoRects()
	{
		return HintPhotoRectsIter().ToArray();
	}

	public IEnumerable<IntVector2D> HintPhotoRectsIter()
	{
		int length = HintPhotoRectsLength;
		for (int i = 0; i < length; i++)
		{
			IntVector2D? intVector2D = HintPhotoRects(i);
			if (intVector2D.HasValue)
			{
				yield return intVector2D.Value;
			}
		}
	}

	public int[] HintUnlockGuessCounts()
	{
		return GetHintUnlockGuessCountsArray();
	}

	public IEnumerable<int> HintUnlockGuessCountsIter()
	{
		int length = HintUnlockGuessCountsLength;
		for (int i = 0; i < length; i++)
		{
			yield return HintUnlockGuessCounts(i);
		}
	}

	public int[] Radius()
	{
		return GetRadiusArray();
	}

	public IEnumerable<int> RadiusIter()
	{
		int length = RadiusLength;
		for (int i = 0; i < length; i++)
		{
			yield return Radius(i);
		}
	}
}
