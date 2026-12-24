function App() {
  return (
    <>
      <header className="header">
        <span className="brand">Task</span>
      </header>

      <main className="page">
        <h1>Your patients in one place</h1>
        <p>This page only shows the theme: colors, fonts, a card, an input and a button.</p>

        <section className="card">
          <h2>Card title</h2>

          <div className="field">
            <label htmlFor="name">Name</label>
            <input id="name" type="text" placeholder="محمد / Mohamed" />
          </div>

          <p className="error">This is how an error looks.</p>

          <button className="button" type="button">Button</button>
        </section>
      </main>
    </>
  )
}

export default App
