using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MoveSplineConfig : IMessage<MoveSplineConfig>, IMessage, IEquatable<MoveSplineConfig>, IDeepCloneable<MoveSplineConfig>, IBufferMessage
{
	public enum MoveOneofCase
	{
		None = 0,
		FrontAxleTracking = 6
	}

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int StartPointIndexFieldNumber = 1;

	private static readonly int StartPointIndexDefaultValue;

	private int startPointIndex_;

	public const int EndPointIndexFieldNumber = 2;

	private static readonly int EndPointIndexDefaultValue;

	private int endPointIndex_;

	public const int IsLookDirFieldNumber = 3;

	private static readonly bool IsLookDirDefaultValue;

	private bool isLookDir_;

	public const int CycleCountFieldNumber = 4;

	private static readonly int CycleCountDefaultValue;

	private int cycleCount_;

	public const int IsCircleFieldNumber = 5;

	private static readonly bool IsCircleDefaultValue;

	private bool isCircle_;

	public const int FrontAxleTrackingFieldNumber = 6;

	private object move_;

	private MoveOneofCase moveCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartPointIndex
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return startPointIndex_;
			}
			return StartPointIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			startPointIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartPointIndex => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndPointIndex
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return endPointIndex_;
			}
			return EndPointIndexDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			endPointIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEndPointIndex => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsLookDir
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return isLookDir_;
			}
			return IsLookDirDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			isLookDir_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsLookDir => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleCount
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return cycleCount_;
			}
			return CycleCountDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			cycleCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCycleCount => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCircle
	{
		get
		{
			if ((_hasBits0 & 0x10) != 0)
			{
				return isCircle_;
			}
			return IsCircleDefaultValue;
		}
		set
		{
			_hasBits0 |= 16;
			isCircle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsCircle => (_hasBits0 & 0x10) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrontAxleTrackingSplineMovePb FrontAxleTracking
	{
		get
		{
			if (moveCase_ != MoveOneofCase.FrontAxleTracking)
			{
				return null;
			}
			return (FrontAxleTrackingSplineMovePb)move_;
		}
		set
		{
			move_ = value;
			moveCase_ = ((value != null) ? MoveOneofCase.FrontAxleTracking : MoveOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOneofCase MoveCase => moveCase_;

	public static MoveSplineConfig Create()
	{
		return new MoveSplineConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineConfig(MoveSplineConfig other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		startPointIndex_ = other.startPointIndex_;
		endPointIndex_ = other.endPointIndex_;
		isLookDir_ = other.isLookDir_;
		cycleCount_ = other.cycleCount_;
		isCircle_ = other.isCircle_;
		if (other.MoveCase == MoveOneofCase.FrontAxleTracking)
		{
			FrontAxleTracking = other.FrontAxleTracking.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveSplineConfig Clone()
	{
		return new MoveSplineConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartPointIndex()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEndPointIndex()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsLookDir()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearCycleCount()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsCircle()
	{
		_hasBits0 &= -17;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMove()
	{
		moveCase_ = MoveOneofCase.None;
		move_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MoveSplineConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MoveSplineConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartPointIndex != other.StartPointIndex)
		{
			return false;
		}
		if (EndPointIndex != other.EndPointIndex)
		{
			return false;
		}
		if (IsLookDir != other.IsLookDir)
		{
			return false;
		}
		if (CycleCount != other.CycleCount)
		{
			return false;
		}
		if (IsCircle != other.IsCircle)
		{
			return false;
		}
		if (!object.Equals(FrontAxleTracking, other.FrontAxleTracking))
		{
			return false;
		}
		if (MoveCase != other.MoveCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HasStartPointIndex)
		{
			num ^= StartPointIndex.GetHashCode();
		}
		if (HasEndPointIndex)
		{
			num ^= EndPointIndex.GetHashCode();
		}
		if (HasIsLookDir)
		{
			num ^= IsLookDir.GetHashCode();
		}
		if (HasCycleCount)
		{
			num ^= CycleCount.GetHashCode();
		}
		if (HasIsCircle)
		{
			num ^= IsCircle.GetHashCode();
		}
		if (moveCase_ == MoveOneofCase.FrontAxleTracking)
		{
			num ^= FrontAxleTracking.GetHashCode();
		}
		num ^= (int)moveCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasStartPointIndex)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StartPointIndex);
		}
		if (HasEndPointIndex)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EndPointIndex);
		}
		if (HasIsLookDir)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsLookDir);
		}
		if (HasCycleCount)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CycleCount);
		}
		if (HasIsCircle)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsCircle);
		}
		if (moveCase_ == MoveOneofCase.FrontAxleTracking)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)FrontAxleTracking);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HasStartPointIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartPointIndex);
		}
		if (HasEndPointIndex)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndPointIndex);
		}
		if (HasIsLookDir)
		{
			num += 2;
		}
		if (HasCycleCount)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleCount);
		}
		if (HasIsCircle)
		{
			num += 2;
		}
		if (moveCase_ == MoveOneofCase.FrontAxleTracking)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FrontAxleTracking);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MoveSplineConfig other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasStartPointIndex)
		{
			StartPointIndex = other.StartPointIndex;
		}
		if (other.HasEndPointIndex)
		{
			EndPointIndex = other.EndPointIndex;
		}
		if (other.HasIsLookDir)
		{
			IsLookDir = other.IsLookDir;
		}
		if (other.HasCycleCount)
		{
			CycleCount = other.CycleCount;
		}
		if (other.HasIsCircle)
		{
			IsCircle = other.IsCircle;
		}
		if (other.MoveCase == MoveOneofCase.FrontAxleTracking)
		{
			if (FrontAxleTracking == null)
			{
				FrontAxleTracking = new FrontAxleTrackingSplineMovePb();
			}
			FrontAxleTracking.MergeFrom(other.FrontAxleTracking);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				StartPointIndex = input.ReadInt32();
				break;
			case 16u:
				EndPointIndex = input.ReadInt32();
				break;
			case 24u:
				IsLookDir = input.ReadBool();
				break;
			case 32u:
				CycleCount = input.ReadInt32();
				break;
			case 40u:
				IsCircle = input.ReadBool();
				break;
			case 50u:
			{
				FrontAxleTrackingSplineMovePb frontAxleTrackingSplineMovePb = new FrontAxleTrackingSplineMovePb();
				if (moveCase_ == MoveOneofCase.FrontAxleTracking)
				{
					frontAxleTrackingSplineMovePb.MergeFrom(FrontAxleTracking);
				}
				input.ReadMessage((IMessage)(object)frontAxleTrackingSplineMovePb);
				FrontAxleTracking = frontAxleTrackingSplineMovePb;
				break;
			}
			}
		}
	}
}
