using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class KurotatoShopStepPbData : IMessage<KurotatoShopStepPbData>, IMessage, IEquatable<KurotatoShopStepPbData>, IDeepCloneable<KurotatoShopStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HasEndLessModeSelectionFieldNumber = 1;

	private bool hasEndLessModeSelection_;

	public const int NextWaveTypeFieldNumber = 2;

	private KurotatoNextWaveType nextWaveType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEndLessModeSelection
	{
		get
		{
			return hasEndLessModeSelection_;
		}
		set
		{
			hasEndLessModeSelection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoNextWaveType NextWaveType
	{
		get
		{
			return nextWaveType_;
		}
		set
		{
			nextWaveType_ = value;
		}
	}

	public static KurotatoShopStepPbData Create()
	{
		return new KurotatoShopStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopStepPbData(KurotatoShopStepPbData other)
		: this()
	{
		hasEndLessModeSelection_ = other.hasEndLessModeSelection_;
		nextWaveType_ = other.nextWaveType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoShopStepPbData Clone()
	{
		return new KurotatoShopStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoShopStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoShopStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HasEndLessModeSelection != other.HasEndLessModeSelection)
		{
			return false;
		}
		if (NextWaveType != other.NextWaveType)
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
		if (HasEndLessModeSelection)
		{
			num ^= HasEndLessModeSelection.GetHashCode();
		}
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			num ^= NextWaveType.GetHashCode();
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
		if (HasEndLessModeSelection)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(HasEndLessModeSelection);
		}
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)NextWaveType);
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
		if (HasEndLessModeSelection)
		{
			num += 2;
		}
		if (NextWaveType != KurotatoNextWaveType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NextWaveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoShopStepPbData other)
	{
		if (other != null)
		{
			if (other.HasEndLessModeSelection)
			{
				HasEndLessModeSelection = other.HasEndLessModeSelection;
			}
			if (other.NextWaveType != KurotatoNextWaveType.Default)
			{
				NextWaveType = other.NextWaveType;
			}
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
				HasEndLessModeSelection = input.ReadBool();
				break;
			case 16u:
				NextWaveType = (KurotatoNextWaveType)input.ReadEnum();
				break;
			}
		}
	}
}
