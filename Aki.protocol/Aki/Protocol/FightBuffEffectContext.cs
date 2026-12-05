using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FightBuffEffectContext : IMessage<FightBuffEffectContext>, IMessage, IEquatable<FightBuffEffectContext>, IDeepCloneable<FightBuffEffectContext>, IBufferMessage
{
	public enum EffectDataOneofCase
	{
		None = 0,
		AttributeEventEffectData = 6
	}

	private static readonly MessageParser<FightBuffEffectContext> _parser = new MessageParser<FightBuffEffectContext>((Func<FightBuffEffectContext>)(() => new FightBuffEffectContext()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int LeftCooldownFieldNumber = 1;

	private static readonly float LeftCooldownDefaultValue = 0f;

	private float leftCooldown_;

	public const int AttributeEventEffectDataFieldNumber = 6;

	private object effectData_;

	private EffectDataOneofCase effectDataCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FightBuffEffectContext> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LeftCooldown
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return leftCooldown_;
			}
			return LeftCooldownDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			leftCooldown_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLeftCooldown => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttributeEventEffectData AttributeEventEffectData
	{
		get
		{
			if (effectDataCase_ != EffectDataOneofCase.AttributeEventEffectData)
			{
				return null;
			}
			return (AttributeEventEffectData)effectData_;
		}
		set
		{
			effectData_ = value;
			effectDataCase_ = ((value != null) ? EffectDataOneofCase.AttributeEventEffectData : EffectDataOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EffectDataOneofCase EffectDataCase => effectDataCase_;

	public static FightBuffEffectContext Create()
	{
		return new FightBuffEffectContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffEffectContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffEffectContext(FightBuffEffectContext other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		leftCooldown_ = other.leftCooldown_;
		if (other.EffectDataCase == EffectDataOneofCase.AttributeEventEffectData)
		{
			AttributeEventEffectData = other.AttributeEventEffectData.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffEffectContext Clone()
	{
		return new FightBuffEffectContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLeftCooldown()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEffectData()
	{
		effectDataCase_ = EffectDataOneofCase.None;
		effectData_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FightBuffEffectContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FightBuffEffectContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LeftCooldown, other.LeftCooldown))
		{
			return false;
		}
		if (!object.Equals(AttributeEventEffectData, other.AttributeEventEffectData))
		{
			return false;
		}
		if (EffectDataCase != other.EffectDataCase)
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
		if (HasLeftCooldown)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LeftCooldown);
		}
		if (effectDataCase_ == EffectDataOneofCase.AttributeEventEffectData)
		{
			num ^= AttributeEventEffectData.GetHashCode();
		}
		num ^= (int)effectDataCase_;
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
		if (HasLeftCooldown)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(LeftCooldown);
		}
		if (effectDataCase_ == EffectDataOneofCase.AttributeEventEffectData)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)AttributeEventEffectData);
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
		if (HasLeftCooldown)
		{
			num += 5;
		}
		if (effectDataCase_ == EffectDataOneofCase.AttributeEventEffectData)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)AttributeEventEffectData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FightBuffEffectContext other)
	{
		if (other == null)
		{
			return;
		}
		if (other.HasLeftCooldown)
		{
			LeftCooldown = other.LeftCooldown;
		}
		if (other.EffectDataCase == EffectDataOneofCase.AttributeEventEffectData)
		{
			if (AttributeEventEffectData == null)
			{
				AttributeEventEffectData = new AttributeEventEffectData();
			}
			AttributeEventEffectData.MergeFrom(other.AttributeEventEffectData);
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
				LeftCooldown = input.ReadFloat();
				break;
			case 50u:
			{
				AttributeEventEffectData attributeEventEffectData = new AttributeEventEffectData();
				if (effectDataCase_ == EffectDataOneofCase.AttributeEventEffectData)
				{
					attributeEventEffectData.MergeFrom(AttributeEventEffectData);
				}
				input.ReadMessage((IMessage)(object)attributeEventEffectData);
				AttributeEventEffectData = attributeEventEffectData;
				break;
			}
			}
		}
	}
}
