<template>
  <div class="container-scroller">
    <div class="container-fluid page-body-wrapper full-page-wrapper">
      <div class="row w-100 m-0">
        <div class="content-wrapper full-page-wrapper d-flex align-items-center auth">
          <div class="card col-lg-5 col-md-8 mx-auto">
            <div class="card-body px-4 px-sm-5 py-5">
              <div class="text-center mb-4">
                <img src="/images/logo.svg" alt="BiblioTech" class="logo" />
              </div>
              <h3 class="card-title text-left mb-4">{{ titulo }}</h3>
              <slot />
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
defineProps<{ titulo: string }>()
</script>

<style scoped>
.logo {
  max-width: 240px;
  width: 70%;
}
</style>
