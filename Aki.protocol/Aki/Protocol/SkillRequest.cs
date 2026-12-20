using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SkillRequest)]
public sealed class SkillRequest : IMessage<SkillRequest>, IMessage, IEquatable<SkillRequest>, IDeepCloneable<SkillRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UseSkillInfoFieldNumber = 7;

	private UseSkillInformation useSkillInfo_;

	public const int SkillNodeInfosFieldNumber = 15;

	private SkillNodeInfo skillNodeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UseSkillInformation UseSkillInfo
	{
		get
		{
			return useSkillInfo_;
		}
		set
		{
			useSkillInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillNodeInfo SkillNodeInfos
	{
		get
		{
			return skillNodeInfos_;
		}
		set
		{
			skillNodeInfos_ = value;
		}
	}

	public static SkillRequest Create()
	{
		return new SkillRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillRequest(SkillRequest other)
		: this()
	{
		useSkillInfo_ = ((other.useSkillInfo_ != null) ? other.useSkillInfo_.Clone() : null);
		skillNodeInfos_ = ((other.skillNodeInfos_ != null) ? other.skillNodeInfos_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SkillRequest Clone()
	{
		return new SkillRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SkillRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SkillRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UseSkillInfo, other.UseSkillInfo))
		{
			return false;
		}
		if (!object.Equals(SkillNodeInfos, other.SkillNodeInfos))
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
		if (useSkillInfo_ != null)
		{
			num ^= UseSkillInfo.GetHashCode();
		}
		if (skillNodeInfos_ != null)
		{
			num ^= SkillNodeInfos.GetHashCode();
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
		if (useSkillInfo_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)UseSkillInfo);
		}
		if (skillNodeInfos_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)SkillNodeInfos);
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
		if (useSkillInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UseSkillInfo);
		}
		if (skillNodeInfos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillNodeInfos);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SkillRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.useSkillInfo_ != null)
		{
			if (useSkillInfo_ == null)
			{
				UseSkillInfo = new UseSkillInformation();
			}
			UseSkillInfo.MergeFrom(other.UseSkillInfo);
		}
		if (other.skillNodeInfos_ != null)
		{
			if (skillNodeInfos_ == null)
			{
				SkillNodeInfos = new SkillNodeInfo();
			}
			SkillNodeInfos.MergeFrom(other.SkillNodeInfos);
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
			case 58u:
				if (useSkillInfo_ == null)
				{
					UseSkillInfo = new UseSkillInformation();
				}
				input.ReadMessage((IMessage)(object)UseSkillInfo);
				break;
			case 122u:
				if (skillNodeInfos_ == null)
				{
					SkillNodeInfos = new SkillNodeInfo();
				}
				input.ReadMessage((IMessage)(object)SkillNodeInfos);
				break;
			}
		}
	}
}
