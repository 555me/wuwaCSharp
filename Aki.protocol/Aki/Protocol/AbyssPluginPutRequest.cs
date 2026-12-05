using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssPluginPutRequest)]
public sealed class AbyssPluginPutRequest : IMessage<AbyssPluginPutRequest>, IMessage, IEquatable<AbyssPluginPutRequest>, IDeepCloneable<AbyssPluginPutRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LittleRoleIdFieldNumber = 6;

	private int littleRoleId_;

	public const int EquipItemsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_equipItems_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> equipItems_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LittleRoleId
	{
		get
		{
			return littleRoleId_;
		}
		set
		{
			littleRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EquipItems => equipItems_;

	public static AbyssPluginPutRequest Create()
	{
		return new AbyssPluginPutRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginPutRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginPutRequest(AbyssPluginPutRequest other)
		: this()
	{
		littleRoleId_ = other.littleRoleId_;
		equipItems_ = other.equipItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssPluginPutRequest Clone()
	{
		return new AbyssPluginPutRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssPluginPutRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssPluginPutRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LittleRoleId != other.LittleRoleId)
		{
			return false;
		}
		if (!equipItems_.Equals(other.equipItems_))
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
		if (LittleRoleId != 0)
		{
			num ^= LittleRoleId.GetHashCode();
		}
		num ^= ((object)equipItems_).GetHashCode();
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
		if (LittleRoleId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(LittleRoleId);
		}
		equipItems_.WriteTo(ref output, _repeated_equipItems_codec);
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
		if (LittleRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LittleRoleId);
		}
		num += equipItems_.CalculateSize(_repeated_equipItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssPluginPutRequest other)
	{
		if (other != null)
		{
			if (other.LittleRoleId != 0)
			{
				LittleRoleId = other.LittleRoleId;
			}
			equipItems_.Add((IEnumerable<int>)other.equipItems_);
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
			case 48u:
				LittleRoleId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				equipItems_.AddEntriesFrom(ref input, _repeated_equipItems_codec);
				break;
			}
		}
	}
}
