using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ServerConfigVersionInfoNotify)]
public sealed class ServerConfigVersionInfoNotify : IMessage<ServerConfigVersionInfoNotify>, IMessage, IEquatable<ServerConfigVersionInfoNotify>, IDeepCloneable<ServerConfigVersionInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UniverseEditorFieldNumber = 12;

	private int universeEditor_;

	public const int PublicJsonFieldNumber = 3;

	private int publicJson_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UniverseEditor
	{
		get
		{
			return universeEditor_;
		}
		set
		{
			universeEditor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PublicJson
	{
		get
		{
			return publicJson_;
		}
		set
		{
			publicJson_ = value;
		}
	}

	public static ServerConfigVersionInfoNotify Create()
	{
		return new ServerConfigVersionInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ServerConfigVersionInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ServerConfigVersionInfoNotify(ServerConfigVersionInfoNotify other)
		: this()
	{
		universeEditor_ = other.universeEditor_;
		publicJson_ = other.publicJson_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ServerConfigVersionInfoNotify Clone()
	{
		return new ServerConfigVersionInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ServerConfigVersionInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ServerConfigVersionInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UniverseEditor != other.UniverseEditor)
		{
			return false;
		}
		if (PublicJson != other.PublicJson)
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
		if (UniverseEditor != 0)
		{
			num ^= UniverseEditor.GetHashCode();
		}
		if (PublicJson != 0)
		{
			num ^= PublicJson.GetHashCode();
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
		if (PublicJson != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PublicJson);
		}
		if (UniverseEditor != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(UniverseEditor);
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
		if (UniverseEditor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UniverseEditor);
		}
		if (PublicJson != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PublicJson);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ServerConfigVersionInfoNotify other)
	{
		if (other != null)
		{
			if (other.UniverseEditor != 0)
			{
				UniverseEditor = other.UniverseEditor;
			}
			if (other.PublicJson != 0)
			{
				PublicJson = other.PublicJson;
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
			case 24u:
				PublicJson = input.ReadInt32();
				break;
			case 96u:
				UniverseEditor = input.ReadInt32();
				break;
			}
		}
	}
}
