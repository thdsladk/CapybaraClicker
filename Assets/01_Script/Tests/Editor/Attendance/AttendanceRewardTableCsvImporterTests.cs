using System;
using NUnit.Framework;

public class AttendanceRewardTableCsvImporterTests
{
    [Test]
    public void 순서가_섞인_7줄을_일차_순서의_보상으로_읽는다()
    {
        // 준비: 일차 순서가 섞이고 빈 줄과 CRLF가 있는 CSV.
        string csv = "day,type,amount\r\n2,Gem,10\r\n1,Gold,500\r\n3,Gem,10\r\n4,Gem,10\r\n5,Gem,10\r\n6,Gem,10\r\n7,Gem,30\r\n\r\n";

        // 실행
        var rewards = AttendanceRewardTableCsvImporter.Parse(csv);

        // 확인: 일차 순서로 7개이고 값이 그대로다.
        Assert.That(rewards.Count, Is.EqualTo(7));
        Assert.That(rewards[0].type, Is.EqualTo("Gold"));
        Assert.That(rewards[0].amount, Is.EqualTo(500));
        Assert.That(rewards[6].amount, Is.EqualTo(30));
    }

    [Test]
    public void 첫_줄이_머리글이_아니면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인
        Assert.Throws<ArgumentException>(() => AttendanceRewardTableCsvImporter.Parse("1,Gem,10\n2,Gem,10"));
    }

    [Test]
    public void 수량이_숫자가_아니면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인
        Assert.Throws<ArgumentException>(() => AttendanceRewardTableCsvImporter.Parse("day,type,amount\n1,Gem,ten"));
    }

    [Test]
    public void 일차가_겹치면_ArgumentException을_던진다()
    {
        // 준비 · 실행 · 확인
        Assert.Throws<ArgumentException>(() => AttendanceRewardTableCsvImporter.Parse("day,type,amount\n1,Gem,10\n1,Gem,10"));
    }
}
