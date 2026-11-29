using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchChangeDiceFaceAction : IMessage<DiceGameMatchChangeDiceFaceAction>, IMessage, IEquatable<DiceGameMatchChangeDiceFaceAction>, IDeepCloneable<DiceGameMatchChangeDiceFaceAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DiceUnitIncIdFieldNumber = 1;

	private int diceUnitIncId_;

	public const int FaceIndexFieldNumber = 2;

	private int faceIndex_;

	public const int FaceInfoFieldNumber = 3;

	private static readonly FieldCodec<DiceGameMatchChangeDiceFaceInfo> _repeated_faceInfo_codec = FieldCodec.ForMessage<DiceGameMatchChangeDiceFaceInfo>(26u, DiceGameMatchChangeDiceFaceInfo.Parser);

	private readonly RepeatedField<DiceGameMatchChangeDiceFaceInfo> faceInfo_ = new RepeatedField<DiceGameMatchChangeDiceFaceInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiceUnitIncId
	{
		get
		{
			return diceUnitIncId_;
		}
		set
		{
			diceUnitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FaceIndex
	{
		get
		{
			return faceIndex_;
		}
		set
		{
			faceIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchChangeDiceFaceInfo> FaceInfo => faceInfo_;

	public static DiceGameMatchChangeDiceFaceAction Create()
	{
		return new DiceGameMatchChangeDiceFaceAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceAction(DiceGameMatchChangeDiceFaceAction other)
		: this()
	{
		diceUnitIncId_ = other.diceUnitIncId_;
		faceIndex_ = other.faceIndex_;
		faceInfo_ = other.faceInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchChangeDiceFaceAction Clone()
	{
		return new DiceGameMatchChangeDiceFaceAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchChangeDiceFaceAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchChangeDiceFaceAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DiceUnitIncId != other.DiceUnitIncId)
		{
			return false;
		}
		if (FaceIndex != other.FaceIndex)
		{
			return false;
		}
		if (!faceInfo_.Equals(other.faceInfo_))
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
		if (DiceUnitIncId != 0)
		{
			num ^= DiceUnitIncId.GetHashCode();
		}
		if (FaceIndex != 0)
		{
			num ^= FaceIndex.GetHashCode();
		}
		num ^= ((object)faceInfo_).GetHashCode();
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
		if (DiceUnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(DiceUnitIncId);
		}
		if (FaceIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(FaceIndex);
		}
		faceInfo_.WriteTo(ref output, _repeated_faceInfo_codec);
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
		if (DiceUnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DiceUnitIncId);
		}
		if (FaceIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaceIndex);
		}
		num += faceInfo_.CalculateSize(_repeated_faceInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchChangeDiceFaceAction other)
	{
		if (other != null)
		{
			if (other.DiceUnitIncId != 0)
			{
				DiceUnitIncId = other.DiceUnitIncId;
			}
			if (other.FaceIndex != 0)
			{
				FaceIndex = other.FaceIndex;
			}
			faceInfo_.Add((IEnumerable<DiceGameMatchChangeDiceFaceInfo>)other.faceInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				DiceUnitIncId = input.ReadInt32();
				break;
			case 16u:
				FaceIndex = input.ReadInt32();
				break;
			case 26u:
				faceInfo_.AddEntriesFrom(ref input, _repeated_faceInfo_codec);
				break;
			}
		}
	}
}
