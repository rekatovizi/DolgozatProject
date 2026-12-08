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
            Assert.That(d.Pontok.Contains(1), Is.True);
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

        [Test]
        public void NincsBukott()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(100);
            d.PontFelvesz(50);
            d.PontFelvesz(60);
            Assert.That(d.Bukas(), Is.EqualTo(0));
        }

        [Test]
        public void VanBukott()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(100);
            d.PontFelvesz(49);
            d.PontFelvesz(60);
            Assert.That(d.Bukas(), Is.EqualTo(1));
        }
        [Test]
        public void BukottNemirt()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(70);
            d.PontFelvesz(60);
            Assert.That(d.Bukas(), Is.EqualTo(0));
        }

        [Test]
        public void ElegsegesVan()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(55);
            d.PontFelvesz(60);
            Assert.That(d.Elegseges(), Is.EqualTo(2));
        }
        [Test]
        public void ElegsegesNincs()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(49);
            d.PontFelvesz(61);
            Assert.That(d.Elegseges(), Is.EqualTo(0));
        }
        [Test]
        public void ElegsegesVan2()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(50);
            d.PontFelvesz(60);
            Assert.That(d.Elegseges(), Is.EqualTo(2));
        }

        [Test]
        public void KozepesVan2()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(65);
            d.PontFelvesz(61);
            Assert.That(d.Kozepes(), Is.EqualTo(2));
        }
        [Test]
        public void KozepesNincs()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(60);
            d.PontFelvesz(71);
            Assert.That(d.Kozepes(), Is.EqualTo(0));
        }
        [Test]
        public void KozepesVan()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(50);
            d.PontFelvesz(70);
            Assert.That(d.Kozepes(), Is.EqualTo(1));
        }
        [Test]
        public void JoVan2()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(75);
            d.PontFelvesz(71);
            Assert.That(d.Jo(), Is.EqualTo(2));
        }
        [Test]
        public void JoNincs()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(81);
            d.PontFelvesz(70);
            Assert.That(d.Jo(), Is.EqualTo(0));
        }
        [Test]
        public void JoVan()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(50);
            d.PontFelvesz(80);
            Assert.That(d.Jo(), Is.EqualTo(1));
        }
        [Test]
        public void JelesVan2()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(81);
            d.PontFelvesz(92);
            Assert.That(d.Jeles(), Is.EqualTo(2));
        }
        [Test]
        public void JelesNincs()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(80);
            d.PontFelvesz(70);
            Assert.That(d.Jeles(), Is.EqualTo(0));
        }
        [Test]
        public void JelesVan()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(50);
            d.PontFelvesz(100);
            Assert.That(d.Jeles(), Is.EqualTo(1));
        }

        [Test]
        public void VanGyanus()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(81);
            d.PontFelvesz(92);
            Assert.That(d.Gyanus(3), Is.True);
        }

        [Test]
        public void NincsGyanus()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(81);
            d.PontFelvesz(92);
            Assert.That(d.Gyanus(2), Is.False);
        }

        [Test]
        public void MinuszGyanus()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(81);
            d.PontFelvesz(92);
            Assert.That(() => d.Gyanus(-1), Throws.TypeOf<ArgumentException>());
        }
        [Test]
        public void NullaGyanus()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(20);
            d.PontFelvesz(9);
            Assert.That(() => d.Gyanus(0), Is.False);
        }

        [Test]
        public void ErvenytelenIgaz()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(9);
            Assert.That(() => d.Ervenytelen(), Is.True);
        }
        [Test]
        public void Ervenytelenhamis()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(1);
            d.PontFelvesz(9);
            Assert.That(() => d.Ervenytelen(), Is.False);
        }
        [Test]
        public void Ervenytelenhamis2()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(10);
            d.PontFelvesz(100);
            d.PontFelvesz(90);
            Assert.That(() => d.Ervenytelen(), Is.False);
        }
        [Test]
        public void Ervenytelenhamis3()
        {
            Dolgozat d = new Dolgozat();
            d.PontFelvesz(-1);
            d.PontFelvesz(-1);
            d.PontFelvesz(9);
            d.PontFelvesz(90);
            Assert.That(() => d.Ervenytelen(), Is.False);
        }

    }
}
