using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneItemSplineRuntimeData : IMessage<SceneItemSplineRuntimeData>, IMessage, IEquatable<SceneItemSplineRuntimeData>, IDeepCloneable<SceneItemSplineRuntimeData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int DistanceAlongPathFieldNumber = 1;

	private static readonly float DistanceAlongPathDefaultValue;

	private float distanceAlongPath_;

	public const int CurPosFieldNumber = 2;

	private Vector curPos_;

	public const int CurRotFieldNumber = 3;

	private Rotator curRot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DistanceAlongPath
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return distanceAlongPath_;
			}
			return DistanceAlongPathDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			distanceAlongPath_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDistanceAlongPath => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector CurPos
	{
		get
		{
			return curPos_;
		}
		set
		{
			curPos_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator CurRot
	{
		get
		{
			return curRot_;
		}
		set
		{
			curRot_ = value;
		}
	}

	public static SceneItemSplineRuntimeData Create()
	{
		return new SceneItemSplineRuntimeData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSplineRuntimeData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSplineRuntimeData(SceneItemSplineRuntimeData other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		distanceAlongPath_ = other.distanceAlongPath_;
		curPos_ = ((other.curPos_ != null) ? other.curPos_.Clone() : null);
		curRot_ = ((other.curRot_ != null) ? other.curRot_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemSplineRuntimeData Clone()
	{
		return new SceneItemSplineRuntimeData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDistanceAlongPath()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemSplineRuntimeData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemSplineRuntimeData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DistanceAlongPath, other.DistanceAlongPath))
		{
			return false;
		}
		if (!object.Equals(CurPos, other.CurPos))
		{
			return false;
		}
		if (!object.Equals(CurRot, other.CurRot))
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
		if (HasDistanceAlongPath)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DistanceAlongPath);
		}
		if (curPos_ != null)
		{
			num ^= CurPos.GetHashCode();
		}
		if (curRot_ != null)
		{
			num ^= CurRot.GetHashCode();
		}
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
		if (HasDistanceAlongPath)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(DistanceAlongPath);
		}
		if (curPos_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)CurPos);
		}
		if (curRot_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)CurRot);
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
		if (HasDistanceAlongPath)
		{
			num += 5;
		}
		if (curPos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurPos);
		}
		if (curRot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurRot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemSplineRuntimeData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasDistanceAlongPath)
		{
			DistanceAlongPath = other.DistanceAlongPath;
		}
		if (other.curPos_ != null)
		{
			if (curPos_ == null)
			{
				CurPos = new Vector();
			}
			CurPos.MergeFrom(other.CurPos);
		}
		if (other.curRot_ != null)
		{
			if (curRot_ == null)
			{
				CurRot = new Rotator();
			}
			CurRot.MergeFrom(other.CurRot);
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
			case 13u:
				DistanceAlongPath = input.ReadFloat();
				break;
			case 18u:
				if (curPos_ == null)
				{
					CurPos = new Vector();
				}
				input.ReadMessage((IMessage)(object)CurPos);
				break;
			case 26u:
				if (curRot_ == null)
				{
					CurRot = new Rotator();
				}
				input.ReadMessage((IMessage)(object)CurRot);
				break;
			}
		}
	}
}
