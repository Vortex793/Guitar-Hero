using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Guitar_Hero
{
    public class NoteRenderer
    {
        private Texture2D _noteSheet;


        private int _columns = 5;
        private int _rows = 5;

        // Row 2 contains the regular star-shaped notes
        private int _noteRow = 2;

        public NoteRenderer(Texture2D noteSheet)
        {
            _noteSheet = noteSheet;
        }

        private Rectangle GetSourceRectangle(int fret)
        {
            int cellWidth = _noteSheet.Width / _columns;

            int left = fret * cellWidth;
            int right = (fret + 1) * _noteSheet.Width / _columns;

            int top = _noteRow * _noteSheet.Height / _rows;
            int bottom = (_noteRow + 1) * _noteSheet.Height / _rows;

            return new Rectangle(
                left,
                top,
                right - left,
                bottom - top
            );

        }

        public void Draw(SpriteBatch spriteBatch, ChartNote note, Vector2 position, float width, float height)
        {
            if (note.Fret < 0 || note.Fret > 4)
                return;

            Rectangle source = GetSourceRectangle(note.Fret);

            Rectangle destination = new Rectangle(
                (int)(position.X - width / 2),
                (int)(position.Y - height / 2),
                (int)width,
                (int)height
            );

            spriteBatch.Draw(
                _noteSheet,
                destination,
                source,
                Color.White
            );
        }
    }
}
