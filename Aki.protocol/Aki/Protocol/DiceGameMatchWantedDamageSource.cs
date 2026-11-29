using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchWantedDamageSource : IMessage<DiceGameMatchWantedDamageSource>, IMessage, IEquatable<DiceGameMatchWantedDamageSource>, IDeepCloneable<DiceGameMatchWantedDamageSource>, IBufferMessage
{
	private static readonly MessageParser<DiceGameMatchWantedDamageSource> _parser = new MessageParser<DiceGameMatchWantedDamageSource>((Func<DiceGameMatchWantedDamageSource>)(() => new DiceGameMatchWantedDamageSource()));

	private UnknownFieldSet _unknownFields;

	public const int SourceIncIdFieldNumber = 1;

	private int sourceIncId_;

	public const int DirectDamageFieldNumber = 2;

	private int directDamage_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameMatchWantedDamageSource> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceIncId
	{
		get
		{
			return sourceIncId_;
		}
		set
		{
			sourceIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DirectDamage
	{
		get
		{
			return directDamage_;
		}
		set
		{
			directDamage_ = value;
		}
	}

	public static DiceGameMatchWantedDamageSource Create()
	{
		return new DiceGameMatchWantedDamageSource();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageSource()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageSource(DiceGameMatchWantedDamageSource other)
		: this()
	{
		sourceIncId_ = other.sourceIncId_;
		directDamage_ = other.directDamage_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchWantedDamageSource Clone()
	{
		return new DiceGameMatchWantedDamageSource(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchWantedDamageSource);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchWantedDamageSource other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceIncId != other.SourceIncId)
		{
			return false;
		}
		if (DirectDamage != other.DirectDamage)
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
		if (SourceIncId != 0)
		{
			num ^= SourceIncId.GetHashCode();
		}
		if (DirectDamage != 0)
		{
			num ^= DirectDamage.GetHashCode();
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
		if (SourceIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SourceIncId);
		}
		if (DirectDamage != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DirectDamage);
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
		if (SourceIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceIncId);
		}
		if (DirectDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirectDamage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchWantedDamageSource other)
	{
		if (other != null)
		{
			if (other.SourceIncId != 0)
			{
				SourceIncId = other.SourceIncId;
			}
			if (other.DirectDamage != 0)
			{
				DirectDamage = other.DirectDamage;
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
				SourceIncId = input.ReadInt32();
				break;
			case 16u:
				DirectDamage = input.ReadInt32();
				break;
			}
		}
	}
}
