using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ModifyBulletParamsRequest)]
public sealed class ModifyBulletParamsRequest : IMessage<ModifyBulletParamsRequest>, IMessage, IEquatable<ModifyBulletParamsRequest>, IDeepCloneable<ModifyBulletParamsRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModifyBulletParamsFieldNumber = 13;

	private ModifyBulletParams modifyBulletParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParams ModifyBulletParams
	{
		get
		{
			return modifyBulletParams_;
		}
		set
		{
			modifyBulletParams_ = value;
		}
	}

	public static ModifyBulletParamsRequest Create()
	{
		return new ModifyBulletParamsRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsRequest(ModifyBulletParamsRequest other)
		: this()
	{
		modifyBulletParams_ = ((other.modifyBulletParams_ != null) ? other.modifyBulletParams_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyBulletParamsRequest Clone()
	{
		return new ModifyBulletParamsRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ModifyBulletParamsRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ModifyBulletParamsRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ModifyBulletParams, other.ModifyBulletParams))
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
		if (modifyBulletParams_ != null)
		{
			num ^= ModifyBulletParams.GetHashCode();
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
		if (modifyBulletParams_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ModifyBulletParams);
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
		if (modifyBulletParams_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ModifyBulletParams);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ModifyBulletParamsRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.modifyBulletParams_ != null)
		{
			if (modifyBulletParams_ == null)
			{
				ModifyBulletParams = new ModifyBulletParams();
			}
			ModifyBulletParams.MergeFrom(other.ModifyBulletParams);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (modifyBulletParams_ == null)
			{
				ModifyBulletParams = new ModifyBulletParams();
			}
			input.ReadMessage((IMessage)(object)ModifyBulletParams);
		}
	}
}
