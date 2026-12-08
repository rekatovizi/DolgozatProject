using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject.Tests
{
    [TestFixture]
    internal class DolgozatTest
    {
        
        [Test]
        public void PontFelvetelMinusz()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(() => d.PontFelvesz(-2), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void PontFelvetelSok()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(() => d.PontFelvesz(101), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void PontFelvetel()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(1);
            Assert.That(d.pontok.Contains(1), Is.True);
        }
        [Test]
        public void MindenkiMegirtaElemNelkül()
        {
            Dolgozat d = new Dolgozat();
            Assert.That(() => d.MindenkiMegirta(), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void MindenkiIrt()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(1);
            d.PontFelvesz(10);
            d.PontFelvesz(20);
            Assert.That(d.MindenkiMegirta(), Is.True);
        }
        [Test]
        public void NemMindenkiIrt()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(10);
            d.PontFelvesz(20);
            Assert.That(d.MindenkiMegirta(), Is.False);
        }

    }
}
