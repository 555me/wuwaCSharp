using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.XboxSettingUpdateRequest)]
public sealed class XboxSettingUpdateRequest : IMessage<XboxSettingUpdateRequest>, IMessage, IEquatable<XboxSettingUpdateRequest>, IDeepCloneable<XboxSettingUpdateRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchXboxUserFieldNumber = 13;

	private bool matchXboxUser_;

	public const int XboxBlockUserCreatedContentViewingFieldNumber = 7;

	private bool xboxBlockUserCreatedContentViewing_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MatchXboxUser
	{
		get
		{
			return matchXboxUser_;
		}
		set
		{
			matchXboxUser_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool XboxBlockUserCreatedContentViewing
	{
		get
		{
			return xboxBlockUserCreatedContentViewing_;
		}
		set
		{
			xboxBlockUserCreatedContentViewing_ = value;
		}
	}

	public static XboxSettingUpdateRequest Create()
	{
		return new XboxSettingUpdateRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public XboxSettingUpdateRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public XboxSettingUpdateRequest(XboxSettingUpdateRequest other)
		: this()
	{
		matchXboxUser_ = other.matchXboxUser_;
		xboxBlockUserCreatedContentViewing_ = other.xboxBlockUserCreatedContentViewing_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public XboxSettingUpdateRequest Clone()
	{
		return new XboxSettingUpdateRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as XboxSettingUpdateRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(XboxSettingUpdateRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchXboxUser != other.MatchXboxUser)
		{
			return false;
		}
		if (XboxBlockUserCreatedContentViewing != other.XboxBlockUserCreatedContentViewing)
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
		if (MatchXboxUser)
		{
			num ^= MatchXboxUser.GetHashCode();
		}
		if (XboxBlockUserCreatedContentViewing)
		{
			num ^= XboxBlockUserCreatedContentViewing.GetHashCode();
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
		if (XboxBlockUserCreatedContentViewing)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(XboxBlockUserCreatedContentViewing);
		}
		if (MatchXboxUser)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(MatchXboxUser);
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
		if (MatchXboxUser)
		{
			num += 2;
		}
		if (XboxBlockUserCreatedContentViewing)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(XboxSettingUpdateRequest other)
	{
		if (other != null)
		{
			if (other.MatchXboxUser)
			{
				MatchXboxUser = other.MatchXboxUser;
			}
			if (other.XboxBlockUserCreatedContentViewing)
			{
				XboxBlockUserCreatedContentViewing = other.XboxBlockUserCreatedContentViewing;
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
			case 56u:
				XboxBlockUserCreatedContentViewing = input.ReadBool();
				break;
			case 104u:
				MatchXboxUser = input.ReadBool();
				break;
			}
		}
	}
}
