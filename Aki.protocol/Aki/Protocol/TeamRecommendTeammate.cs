using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TeamRecommendTeammate : IMessage<TeamRecommendTeammate>, IMessage, IEquatable<TeamRecommendTeammate>, IDeepCloneable<TeamRecommendTeammate>, IBufferMessage
{
	private static readonly MessageParser<TeamRecommendTeammate> _parser = new MessageParser<TeamRecommendTeammate>((Func<TeamRecommendTeammate>)(() => new TeamRecommendTeammate()));

	private UnknownFieldSet _unknownFields;

	public const int MainFieldNumber = 1;

	private TeamRecommendRoleInfo main_;

	public const int SparesFieldNumber = 2;

	private static readonly FieldCodec<TeamRecommendRoleInfo> _repeated_spares_codec = FieldCodec.ForMessage<TeamRecommendRoleInfo>(18u, TeamRecommendRoleInfo.Parser);

	private readonly RepeatedField<TeamRecommendRoleInfo> spares_ = new RepeatedField<TeamRecommendRoleInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TeamRecommendTeammate> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendRoleInfo Main
	{
		get
		{
			return main_;
		}
		set
		{
			main_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TeamRecommendRoleInfo> Spares => spares_;

	public static TeamRecommendTeammate Create()
	{
		return new TeamRecommendTeammate();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendTeammate()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendTeammate(TeamRecommendTeammate other)
		: this()
	{
		main_ = ((other.main_ != null) ? other.main_.Clone() : null);
		spares_ = other.spares_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TeamRecommendTeammate Clone()
	{
		return new TeamRecommendTeammate(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TeamRecommendTeammate);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TeamRecommendTeammate other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Main, other.Main))
		{
			return false;
		}
		if (!spares_.Equals(other.spares_))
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
		if (main_ != null)
		{
			num ^= Main.GetHashCode();
		}
		num ^= ((object)spares_).GetHashCode();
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
		if (main_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Main);
		}
		spares_.WriteTo(ref output, _repeated_spares_codec);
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
		if (main_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Main);
		}
		num += spares_.CalculateSize(_repeated_spares_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TeamRecommendTeammate other)
	{
		if (other == null)
		{
			return;
		}
		if (other.main_ != null)
		{
			if (main_ == null)
			{
				Main = new TeamRecommendRoleInfo();
			}
			Main.MergeFrom(other.Main);
		}
		spares_.Add((IEnumerable<TeamRecommendRoleInfo>)other.spares_);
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
			case 10u:
				if (main_ == null)
				{
					Main = new TeamRecommendRoleInfo();
				}
				input.ReadMessage((IMessage)(object)Main);
				break;
			case 18u:
				spares_.AddEntriesFrom(ref input, _repeated_spares_codec);
				break;
			}
		}
	}
}
