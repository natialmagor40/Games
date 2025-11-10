export default function Board({ size = 10, shots = [], ships = [], hideShips = false, onCellClick }) {
	const grid = Array.from({ length: size }, () => Array.from({ length: size }, () => ({ ship: false, hit: false })));

	ships.forEach(s => {
		(s.positions || []).forEach(p => {
			if (p.row >= 0 && p.row < size && p.col >= 0 && p.col < size) {
				grid[p.row][p.col].ship = true;
			}
		});
	});
	shots.forEach(p => {
		if (p.row >= 0 && p.row < size && p.col >= 0 && p.col < size) {
			grid[p.row][p.col].hit = true;
		}
	});

	return (
		<div className="board" style={{ gridTemplateColumns: `repeat(${size}, 32px)` }}>
			{grid.flatMap((row, r) =>
				row.map((cell, c) => {
					const isHit = cell.hit && cell.ship;
					const isMiss = cell.hit && !cell.ship;
					const showShip = cell.ship && !hideShips;
					const className = [
						'cell',
						showShip ? 'ship' : '',
						isHit ? 'hit' : '',
						isMiss ? 'miss' : ''
					].join(' ').trim();
					return (
						<button
							key={`${r}-${c}`}
							className={className}
							onClick={() => onCellClick && onCellClick({ row: r, col: c })}
						>
							{/* empty - purely visual */}
						</button>
					);
				})
			)}
		</div>
	);
}


