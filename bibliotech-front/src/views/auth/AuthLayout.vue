<template>
  <div class="auth-fundo">
    <div class="auth-cartao">
      <div class="auth-topo">
        <img src="/images/logo.svg" alt="BiblioTech" class="auth-logo" />
        <p class="auth-subtitulo">Sistema de gestão da biblioteca</p>
      </div>
      <slot />
    </div>
  </div>
</template>

<style scoped>
.auth-fundo {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 1.5rem;
  background:
    radial-gradient(circle at 15% 20%, rgba(0, 144, 231, 0.12), transparent 40%),
    radial-gradient(circle at 85% 80%, rgba(143, 95, 232, 0.1), transparent 40%),
    #0b0c10;
}
.auth-cartao {
  width: 100%;
  max-width: 420px;
  padding: 2.5rem 2.25rem 2rem;
  border: 1px solid #2c2e33;
  border-radius: 18px;
  background: #191c24;
  box-shadow: 0 20px 50px rgba(0, 0, 0, 0.45);
}
.auth-topo {
  text-align: center;
  margin-bottom: 2rem;
}
.auth-logo {
  width: 200px;
  max-width: 70%;
}
.auth-subtitulo {
  margin: 0.6rem 0 0;
  color: #6c7293;
  font-size: 0.875rem;
}
</style>
