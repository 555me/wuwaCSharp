using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchUpdateBadgeMarkAction : IMessage<DiceGameMatchUpdateBadgeMarkAction>, IMessage, IEquatable<DiceGameMatchUpdateBadgeMarkAction>, IDeepCloneable<DiceGameMatchUpdateBadgeMarkAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnitIncIdFieldNumber = 1;

	private int unitIncId_;

	public const int UpdateMarkFieldNumber = 2;

	private static readonly FieldCodec<DiceGameBadgeMarkInfo> _repeated_updateMark_codec = FieldCodec.ForMessage<DiceGameBadgeMarkInfo>(18u, DiceGameBadgeMarkInfo.Parser);

	private readonly RepeatedField<DiceGameBadgeMarkInfo> updateMark_ = new RepeatedField<DiceGameBadgeMarkInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnitIncId
	{
		get
		{
			return unitIncId_;
		}
		set
		{
			unitIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameBadgeMarkInfo> UpdateMark => updateMark_;

	public static DiceGameMatchUpdateBadgeMarkAction Create()
	{
		return new DiceGameMatchUpdateBadgeMarkAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateBadgeMarkAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateBadgeMarkAction(DiceGameMatchUpdateBadgeMarkAction other)
		: this()
	{
		unitIncId_ = other.unitIncId_;
		updateMark_ = other.updateMark_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchUpdateBadgeMarkAction Clone()
	{
		return new DiceGameMatchUpdateBadgeMarkAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchUpdateBadgeMarkAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchUpdateBadgeMarkAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UnitIncId != other.UnitIncId)
		{
			return false;
		}
		if (!updateMark_.Equals(other.updateMark_))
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
		if (UnitIncId != 0)
		{
			num ^= UnitIncId.GetHashCode();
		}
		num ^= ((object)updateMark_).GetHashCode();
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
		if (UnitIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(UnitIncId);
		}
		updateMark_.WriteTo(ref output, _repeated_updateMark_codec);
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
		if (UnitIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnitIncId);
		}
		num += updateMark_.CalculateSize(_repeated_updateMark_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchUpdateBadgeMarkAction other)
	{
		if (other != null)
		{
			if (other.UnitIncId != 0)
			{
				UnitIncId = other.UnitIncId;
			}
			updateMark_.Add((IEnumerable<DiceGameBadgeMarkInfo>)other.updateMark_);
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
				UnitIncId = input.ReadInt32();
				break;
			case 18u:
				updateMark_.AddEntriesFrom(ref input, _repeated_updateMark_codec);
				break;
			}
		}
	}
}
