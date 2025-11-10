import { useEffect, useMemo, useState } from 'react'
import Board from './components/Board.jsx'
import { createGame, getGame, placeShips, fire } from './api.js'

const Fleet = [
	{ name: 'Carrier', size: 5 },
	{ name: 'Battleship', size: 4 },
	{ name: 'Cruiser', size: 3 },
	{ name: 'Submarine', size: 3 },
	{ name: 'Destroyer', size: 2 }
]

function defaultPlacements() {
	// Simple deterministic placement
	return [
		{ name: 'Carrier', size: 5, start: { row: 0, col: 0 }, orientation: 0 },
		{ name: 'Battleship', size: 4, start: { row: 2, col: 0 }, orientation: 0 },
		{ name: 'Cruiser', size: 3, start: { row: 4, col: 0 }, orientation: 0 },
		{ name: 'Submarine', size: 3, start: { row: 6, col: 0 }, orientation: 0 },
		{ name: 'Destroyer', size: 2, start: { row: 8, col: 0 }, orientation: 0 }
	]
}

export default function App() {
	const [gameId, setGameId] = useState(null)
	const [game, setGame] = useState(null)
	const [error, setError] = useState('')
	const [placing, setPlacing] = useState(false)
	const [loading, setLoading] = useState(false)

	useEffect(() => {
		(async () => {
			setError('')
			try {
				const { gameId } = await createGame()
				setGameId(gameId)
				const state = await getGame(gameId)
				setGame(state)
			} catch (e) {
				setError(e.message || 'Failed to start game')
			}
		})()
	}, [])

	const canShoot = useMemo(() => {
		return game && game.playerReady && game.aiReady && game.isPlayerTurn && !game.isOver
	}, [game])

	async function handleAutoPlace() {
		if (!gameId) return
		setPlacing(true)
		setError('')
		try {
			const state = await placeShips(gameId, defaultPlacements())
			setGame(state)
		} catch (e) {
			setError(e.message)
		} finally {
			setPlacing(false)
		}
	}

	async function handleFireCell(pos) {
		if (!canShoot || !gameId) return
		setLoading(true)
		setError('')
		try {
			const state = await fire(gameId, pos)
			setGame(state)
		} catch (e) {
			setError(e.message)
		} finally {
			setLoading(false)
		}
	}

	async function refresh() {
		if (!gameId) return
		try {
			const state = await getGame(gameId)
			setGame(state)
		} catch (e) {
			// ignore
		}
	}

	return (
		<div className="app">
			<h1>Battleship</h1>
			<div className="toolbar">
				{!game?.playerReady && (
					<button onClick={handleAutoPlace} disabled={placing}>
						{placing ? 'Placing…' : 'Auto-Place My Fleet'}
					</button>
				)}
				<button onClick={refresh}>Refresh</button>
				{error && <span className="error">{error}</span>}
			</div>
			{game && (
				<div className="boards">
					<div className="panel">
						<h2>Your Board</h2>
						<Board
							size={game.player.size}
							ships={game.player.ships}
							shots={game.ai.shots}
							hideShips={false}
						/>
					</div>
					<div className="panel">
						<h2>Enemy Waters</h2>
						<p className="hint">{canShoot ? 'Click to fire' : (game?.isOver ? `Game over — ${game?.winner === 'player' ? 'You win!' : 'AI wins.'}` : 'Waiting…')}</p>
						<Board
							size={game.ai.size}
							ships={[]} // hide AI positions
							shots={game.player.shots}
							hideShips={true}
							onCellClick={handleFireCell}
						/>
					</div>
				</div>
			)}
		</div>
	)
}


